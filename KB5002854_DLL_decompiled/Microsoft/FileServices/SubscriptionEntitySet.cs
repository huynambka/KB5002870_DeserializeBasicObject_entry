using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Webhooks;
using Microsoft.Vroom.Providers;
using Newtonsoft.Json;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", CollectionChildItemType = typeof(Subscription), CollectionCreateEntityMethodClientName = "Add", CollectionIndexerMethodClientName = "GetById", RequiredRight = ResourceRight.None, ServerTypeId = "bf35b63f-a6d4-4c43-aa1b-2d136a8f107e", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class SubscriptionEntitySet : IEnumerable<Subscription>, IEnumerable
{
	internal static readonly Type SPVroomWebhookEventReceiverType = typeof(SPVroomWebhookItemEventReceiver);

	internal static readonly string SocketIoSubscriptionClientState = "system-managed:8082D436-D8DA-458D-96AD-34C902B73F37";

	private static readonly string SPVroomWebhookEventReceiverAssemblyName = typeof(SPVroomWebhookItemEventReceiver).Assembly.FullName;

	private static readonly string SPVroomWebhookEventReceiverClassName = typeof(SPVroomWebhookItemEventReceiver).FullName;

	private static readonly string SPWebhookItemEventReceiverAssemblyName = typeof(SPWebhookItemEventReceiver).Assembly.FullName;

	private static readonly string SPWebhookItemEventReceiverClassName = typeof(SPWebhookItemEventReceiver).FullName;

	private static readonly Guid filterKillSwitch = new Guid("85E90AC4-171A-44E1-A615-25C6882DDA4E");

	internal static readonly Guid emailSubscriptionsKillSwitch = new Guid("AD0C1DA8-5F6A-44D0-AE1F-E83281FA0F76");

	private readonly FileSystemItem item;

	private readonly IList<Subscription> subscriptions;

	public SubscriptionEntitySet(FileSystemItem item)
	{
		this.item = item;
		subscriptions = ExtractSubscriptions(this.item);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public Subscription Add(Subscription subscription)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		if (subscription.IsNotificationServiceRequest())
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PushNotificationSubscriptionInVROOM))
			{
				return AddNotificationSubscription(subscription);
			}
			throw new NotImplementedException();
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.AddSubscriptionMonitoringData.APIName, TaggingUtilities.ReserveTag(17958345u), TaggingUtilities.ReserveTag(17958346u), TaggingUtilities.ReserveTag(17958347u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			Subscription.AssertStateForWrite(subscription, isCreate: true);
			GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)2048);
			string id;
			try
			{
				if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomWebhooksEventReceiver))
				{
					if (!FeatureHelper.Instance.IsKilled(filterKillSwitch, "7/31/2017", "VroomFasterWebhooks") && subscription.Resource != null)
					{
						try
						{
							SPVroomWebhookItemEventReceiver.ValidateFilters(subscription.Resource);
						}
						catch
						{
							throw new NotImplementedException("Non supported type of Filter");
						}
					}
					id = SPWebhookUtilities.AddWebhook(item.Drive.List, subscription.NotificationUrl, subscription.ClientState, subscription.ExpirationDateTime, SPVroomWebhookEventReceiverType, subscription.Resource).ToString();
				}
				else
				{
					id = SPWebhookUtilities.AddWebhook(item.Drive.List, subscription.NotificationUrl, subscription.ClientState, subscription.ExpirationDateTime, (Type)null, (string)null).ToString();
				}
			}
			catch (Exception ex)
			{
				Subscription.ConvertWebhookException(subscription, ex, MonitoringDataProvider.AddSubscriptionMonitoringData);
				throw;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			Subscription subscription2 = subscriptions.FirstOrDefault((Subscription x) => x.Id == id);
			if (subscription2 != null)
			{
				if (SPAppRequestContext.Current == null || SPAppRequestContext.Current.AppIdentifier != subscription2.AppIdentifier)
				{
					throw new AccessDeniedFileServiceException(MonitoringDataProvider.AddSubscriptionMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified 'notificationUrl' is in use by another application and cannot be reused");
				}
				if (RESTfulOperationContext.Current != null)
				{
					RESTfulOperationContext.Current.StatusCode = HttpStatusCode.OK;
				}
				return subscription2;
			}
			if (!FeatureHelper.Instance.IsKilled(filterKillSwitch, "7/31/2017", "VroomFasterWebhooks") && subscription.Resource != null)
			{
				try
				{
					SPVroomWebhookItemEventReceiver.ValidateFilters(subscription.Resource);
				}
				catch
				{
					throw new Exception("Non supported type of Filter");
				}
			}
			Subscription subscription3 = new Subscription(item);
			subscription3.ClientState = subscription.ClientState;
			subscription3.ExpirationDateTime = subscription.ExpirationDateTime;
			subscription3.Id = id;
			subscription3.NotificationUrl = subscription.NotificationUrl;
			subscription3.Resource = subscription.Resource;
			return subscription3;
		}
		catch (Exception e)
		{
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.AddSubscriptionMonitoringData, e, val);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public Subscription GetById(string id)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		Subscription subscription = null;
		subscription = GetNotificationSubscriptionById(id);
		if (subscription != null)
		{
			return subscription;
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.GetSubscriptionMonitoringData.APIName, TaggingUtilities.ReserveTag(17958348u), TaggingUtilities.ReserveTag(17958349u), TaggingUtilities.ReserveTag(17958350u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			subscription = subscriptions.FirstOrDefault((Subscription x) => x.Id == id);
			if (subscription == null)
			{
				throw new ItemNotFoundFileServiceException(null);
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return subscription;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetSubscriptionMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "socketIo", Internal = true, RequiredRight = ResourceRight.None)]
	public Subscription GetSocketIoSubscription()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.GetSocketIoSubscriptionMonitoringData.APIName, TaggingUtilities.ReserveTag(25236124u), TaggingUtilities.ReserveTag(25236125u), TaggingUtilities.ReserveTag(25236126u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			bool flag = false;
			Subscription subscription = subscriptions.FirstOrDefault((Subscription x) => x.IsSocketIoSubscription());
			if (subscription != null)
			{
				if (PushChannelManager.IsNotificationUrlValid(subscription.NotificationUrl))
				{
					if (subscription.ExpirationDateTime <= utcNow.AddMinutes(5.0))
					{
						subscription.Patch(new Subscription
						{
							ExpirationDateTime = utcNow.AddMinutes(30.0)
						});
					}
				}
				else
				{
					flag = true;
				}
			}
			if (subscription == null || flag)
			{
				RegisterResponse val2 = PushChannelManager.Register();
				if (val2 == null || string.IsNullOrEmpty(val2.WebhookUrl))
				{
					throw new GeneralFileServiceException(MonitoringDataProvider.GetSocketIoSubscriptionMonitoringData, exposeMessageToClient: true, isExpected: false, null, "An error occured while trying to create a new PushChannel subscription");
				}
				Subscription subscription2 = new Subscription();
				subscription2.ExpirationDateTime = utcNow.AddMinutes(30.0);
				subscription2.NotificationUrl = val2.WebhookUrl;
				subscription2.ClientState = SocketIoSubscriptionClientState;
				Subscription subscription3 = subscription2;
				if (subscription == null)
				{
					subscription = Add(subscription3);
				}
				else
				{
					subscription.Patch(subscription3);
				}
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return subscription;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetSocketIoSubscriptionMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Subscription GetNotificationSubscriptionById(string id)
	{
		if (Subscription.IsNotificationServiceSubscriptionId(id))
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PushNotificationSubscriptionInVROOM))
			{
				Subscription subscription = new Subscription(item);
				subscription.Id = id;
				return subscription;
			}
			throw new NotImplementedException();
		}
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Subscription>)this).GetEnumerator();
	}

	IEnumerator<Subscription> IEnumerable<Subscription>.GetEnumerator()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (SPAppRequestContext.Current == null)
		{
			return Enumerable.Empty<Subscription>().GetEnumerator();
		}
		if (!FeatureHelper.Instance.IsKilled(emailSubscriptionsKillSwitch, "2/2/2018", "EmailNotificationSubscriptionAPI"))
		{
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.GetNotificationSubscriptionsMonitoringData.APIName, TaggingUtilities.ReserveTag(36844512u), TaggingUtilities.ReserveTag(36844513u), TaggingUtilities.ReserveTag(36844514u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				List<Subscription> list = new List<Subscription>();
				try
				{
					string url = item.Drive.Web.Url;
					string notificationSubscriptions = NotificationManager.GetNotificationSubscriptions(url);
					List<Subscription> collection = JsonConvert.DeserializeObject<List<Subscription>>(notificationSubscriptions);
					list.AddRange(collection);
				}
				catch (Exception ex)
				{
					((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
				}
				string currentAppIdentifier = SPAppRequestContext.Current.AppIdentifier;
				List<Subscription> collection2 = subscriptions.Where((Subscription x) => x.AppIdentifier == currentAppIdentifier).ToList();
				list.AddRange(collection2);
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				return list.GetEnumerator();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		string currentAppIdentifier2 = SPAppRequestContext.Current.AppIdentifier;
		return subscriptions.Where((Subscription x) => x.AppIdentifier == currentAppIdentifier2).GetEnumerator();
	}

	private Subscription AddNotificationSubscription(Subscription subscription)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.AddPushNotificationSubscriptionMonitoringData.APIName, TaggingUtilities.ReserveTag(18974430u), TaggingUtilities.ReserveTag(18974431u), TaggingUtilities.ReserveTag(18974432u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			string text = null;
			try
			{
				string url = item.Drive.Web.Url;
				string text2 = JsonConvert.SerializeObject((object)subscription);
				text = NotificationManager.CreatePushNotificationSubscription(text2, url);
			}
			catch (WebException webEx)
			{
				Subscription.ConvertPushNotificationWebException(MonitoringDataProvider.AddPushNotificationSubscriptionMonitoringData, webEx);
				throw;
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (!FeatureHelper.Instance.IsKilled(emailSubscriptionsKillSwitch, "2/2/2018", "EmailNotificationSubscriptionAPI"))
				{
					Subscription result = JsonConvert.DeserializeObject<Subscription>(text);
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					return result;
				}
				Subscription subscription2 = JsonConvert.DeserializeObject<Subscription>(text);
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				Subscription subscription3 = new Subscription(item);
				subscription3.ClientState = subscription.ClientState;
				subscription3.ExpirationDateTime = subscription.ExpirationDateTime;
				subscription3.Id = subscription2.Id;
				subscription3.NotificationUrl = subscription.NotificationUrl;
				subscription3.Resource = subscription.Resource;
				return subscription3;
			}
			MonitoringData addPushNotificationSubscriptionMonitoringData = MonitoringDataProvider.AddPushNotificationSubscriptionMonitoringData;
			string message = "Result is null";
			throw new GeneralFileServiceException(addPushNotificationSubscriptionMonitoringData, exposeMessageToClient: false, isExpected: false, null, message);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static IList<Subscription> ExtractSubscriptions(FileSystemItem item)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		SortedList<Guid, Subscription> sortedList = new SortedList<Guid, Subscription>();
		try
		{
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			GrantAdditionalPermissionsInScope val = ((current == null || !"socketIo".Equals(current.WildcardPath, StringComparison.OrdinalIgnoreCase)) ? ((GrantAdditionalPermissionsInScope)null) : new GrantAdditionalPermissionsInScope((SPBasePermissions)1));
			try
			{
				IEnumerable<SPEventReceiverDefinition> enumerable = SPWebhookUtilities.WebhookEventReceivers(item.Drive.List);
				foreach (SPEventReceiverDefinition item2 in enumerable)
				{
					try
					{
						SPWebhookProperties val2 = new SPWebhookProperties();
						val2.DeserializeFromString(item2.Data);
						if (!sortedList.ContainsKey(val2.Id))
						{
							sortedList.Add(val2.Id, new Subscription(item)
							{
								AppIdentifier = item2.AppIdentifier,
								ClientState = val2.Context,
								ExpirationDateTime = val2.ExpirationDateTime,
								Id = val2.Id.ToString(),
								NotificationUrl = item2.Url,
								Resource = val2.Resource
							});
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(TaggingUtilities.ReserveTag(36844548u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Swallowing bad event receiver (Data='{0}', Exception='{1}', Message='{2}')", new object[3]
						{
							item2.Data,
							ex.GetType().Name,
							ex.Message
						});
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex2)
		{
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(36545814u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Unable to retrieve subscriptions for the current drive ({0}: {1})", ex2.GetType().Name, ex2.Message);
		}
		return sortedList.Values;
	}
}
