using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Webhooks;
using Newtonsoft.Json;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "subscription", RequiredRight = ResourceRight.None, ServerTypeId = "00b887b9-141d-47ca-820c-a4c783d8fbe1", ClientLibraryTargets = ClientLibraryTargets.RESTful, EntityKeyPropertyNames = "Id", DeleteMethodClientName = "Delete", ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "Patch")]
[DataContract]
internal class Subscription
{
	internal const string pushNotificationSubscriptionPrefix = "push_";

	internal const string emailNotificationSubscriptionPrefix = "email_";

	private const string pushSubscriptionNotificationUrl = "notificationservice://";

	private const string emailSubscriptionNotificationUrl = "mailto:";

	private readonly FileSystemItem item;

	[ClientCallableProperty(Name = "resource", RequiredRight = ResourceRight.None)]
	[DataMember]
	public string Resource { get; set; }

	[ClientCallableProperty(Name = "clientState", RequiredRight = ResourceRight.None)]
	public string ClientState { get; set; }

	[ClientCallableProperty(Name = "expirationDateTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	[DataMember]
	public DateTime ExpirationDateTime { get; set; }

	[ClientCallableProperty(Name = "id", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	[DataMember]
	public string Id { get; set; }

	[ClientCallableProperty(Name = "notificationUrl", RequiredRight = ResourceRight.None)]
	[DataMember]
	public string NotificationUrl { get; set; }

	[ClientCallableProperty(Name = "scenarios", RequiredRight = ResourceRight.None)]
	[DataMember]
	public string[] Scenarios { get; set; }

	internal string AppIdentifier { get; set; }

	internal Uri UrlPath
	{
		get
		{
			if (!FeatureHelper.Instance.IsKilled(SubscriptionEntitySet.emailSubscriptionsKillSwitch, "2/2/2018", "EmailNotificationSubscriptionAPI") && IsNotificationServiceSubscriptionId(Id))
			{
				return null;
			}
			AssertItem();
			return new Uri(SPUrlUtility.CombineUrl(new string[3]
			{
				item.UrlPath.ToString(),
				"subscriptions",
				Id
			}), UriKind.Relative);
		}
	}

	private Guid IdAsGuid
	{
		get
		{
			if (Id == null || !Guid.TryParse(Id, out var result))
			{
				throw new GeneralFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Request is attempting to execute in an unexpected state - id is not valid");
			}
			return result;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public Subscription()
	{
		ExpirationDateTime = DateTime.MinValue;
	}

	public Subscription(FileSystemItem item)
		: this()
	{
		this.item = item;
	}

	public static void AssertStateForWrite(Subscription subscription, bool isCreate)
	{
		if (subscription == null)
		{
			string message = "Subscription must be provided";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		if (subscription.Id != null)
		{
			string message2 = "Cannot provide the subscription's 'id'";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
		}
		if (isCreate)
		{
			if (subscription.ExpirationDateTime == DateTime.MinValue)
			{
				string message3 = "Must provide the subscription's 'expirationDateTime'";
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message3);
			}
			if (subscription.NotificationUrl == null)
			{
				string message4 = "Must provide the subscription's 'notificationUrl'";
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message4);
			}
		}
	}

	public static void ConvertWebhookException(Subscription subscription, Exception ex, MonitoringData monitoringData)
	{
		if (ex is ArgumentException { ParamName: "clientState" })
		{
			string message = "The value provided for 'clientState' is too long";
			throw new BadArgumentFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, message);
		}
		if (ex is ArgumentOutOfRangeException { ParamName: "expirationDateTime" })
		{
			string message2 = "The value provided for 'expirationDateTime' is out of range";
			throw new BadArgumentFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, message2);
		}
		if (ex is InvalidOperationException ex4 && ex4.Message.Contains(subscription.NotificationUrl))
		{
			throw new InvalidRequestFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, ex, "Verification of 'notificationUrl' failed");
		}
	}

	public static void ConvertPushNotificationWebException(MonitoringData monitoringData, WebException webEx)
	{
		if (webEx.Response == null)
		{
			return;
		}
		HttpStatusCode statusCode = ((HttpWebResponse)webEx.Response).StatusCode;
		string text = string.Empty;
		using (HttpWebResponse httpWebResponse = (HttpWebResponse)webEx.Response)
		{
			using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
			text = streamReader.ReadToEnd();
		}
		switch (statusCode)
		{
		case HttpStatusCode.BadRequest:
		case HttpStatusCode.NotAcceptable:
		case HttpStatusCode.UnsupportedMediaType:
		{
			string message6 = text;
			throw new InvalidRequestFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, message6);
		}
		case HttpStatusCode.Unauthorized:
		{
			string message5 = text;
			throw new UnauthenticatedFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, message5);
		}
		case HttpStatusCode.NotImplemented:
		{
			string message4 = text;
			throw new NotSupportedFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, message4);
		}
		case HttpStatusCode.MethodNotAllowed:
		{
			string message3 = text;
			throw new NotAllowedFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, message3);
		}
		case HttpStatusCode.InternalServerError:
		case HttpStatusCode.BadGateway:
		case HttpStatusCode.ServiceUnavailable:
		case HttpStatusCode.GatewayTimeout:
		{
			string message2 = text;
			throw new ServiceNotAvailableFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: false, null, message2);
		}
		default:
		{
			string message = text;
			throw new GeneralFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: false, null, message);
		}
		}
	}

	internal bool IsNotificationServiceRequest()
	{
		if (string.IsNullOrEmpty(NotificationUrl))
		{
			return false;
		}
		if (!NotificationUrl.StartsWith("notificationservice://"))
		{
			return NotificationUrl.StartsWith("mailto:");
		}
		return true;
	}

	internal static bool IsNotificationServiceSubscriptionId(string id)
	{
		if (!string.IsNullOrEmpty(id) && (id.StartsWith("push_", StringComparison.InvariantCulture) || id.StartsWith("email_", StringComparison.InvariantCulture)))
		{
			return true;
		}
		return false;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public void Delete()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		if (IsNotificationServiceSubscriptionId(Id))
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PushNotificationSubscriptionInVROOM))
			{
				DeleteNotificationSubscription();
				return;
			}
			throw new NotImplementedException();
		}
		if (IsSocketIoSubscription())
		{
			throw new UnauthorizedAccessException("The request is not allowed.");
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.DeleteSubscriptionMonitoringData.APIName, TaggingUtilities.ReserveTag(17958339u), TaggingUtilities.ReserveTag(17958340u), TaggingUtilities.ReserveTag(17958341u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			AssertItem();
			GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)2048);
			try
			{
				SPWebhookUtilities.RemoveWebhook(item.Drive.List, IdAsGuid);
			}
			catch (Exception ex)
			{
				ConvertWebhookException(this, ex, MonitoringDataProvider.DeleteSubscriptionMonitoringData);
				throw;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception e)
		{
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DeleteSubscriptionMonitoringData, e, val);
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

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public Subscription Patch(Subscription subscription)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		if (IsNotificationServiceRequest() && IsNotificationServiceSubscriptionId(Id))
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PushNotificationSubscriptionInVROOM))
			{
				return UpdateNotificationSubscription(subscription);
			}
			throw new NotImplementedException();
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.UpdateSubscriptionMonitoringData.APIName, TaggingUtilities.ReserveTag(17958342u), TaggingUtilities.ReserveTag(17958343u), TaggingUtilities.ReserveTag(17958344u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			AssertItem();
			AssertStateForWrite(subscription, isCreate: false);
			if (subscription.Resource != null)
			{
				Resource = subscription.Resource;
			}
			if (subscription.ClientState != null)
			{
				ClientState = subscription.ClientState;
			}
			if (subscription.ExpirationDateTime != DateTime.MinValue)
			{
				ExpirationDateTime = subscription.ExpirationDateTime;
			}
			if (subscription.NotificationUrl != null)
			{
				NotificationUrl = subscription.NotificationUrl;
			}
			GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)2048);
			try
			{
				SPWebhookUtilities.UpdateWebhook(item.Drive.List, IdAsGuid, NotificationUrl, ClientState, ExpirationDateTime, Resource);
			}
			catch (Exception ex)
			{
				ConvertWebhookException(this, ex, MonitoringDataProvider.UpdateSubscriptionMonitoringData);
				throw;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return this;
		}
		catch (Exception e)
		{
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.UpdateSubscriptionMonitoringData, e, val);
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

	internal bool IsSocketIoSubscription()
	{
		if (ClientState == SubscriptionEntitySet.SocketIoSubscriptionClientState)
		{
			return PushChannelManager.IsPushChannelUrl(NotificationUrl);
		}
		return false;
	}

	private Subscription UpdateNotificationSubscription(Subscription subscription)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.UpdatePushNotificationSubscriptionMonitoringData.APIName, TaggingUtilities.ReserveTag(18974424u), TaggingUtilities.ReserveTag(18974425u), TaggingUtilities.ReserveTag(18974426u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			string text = null;
			try
			{
				string url = item.Drive.Web.Url;
				string text2 = JsonConvert.SerializeObject((object)subscription);
				text = NotificationManager.UpdatePushNotificationSubscription(text2, Id, url);
			}
			catch (WebException webEx)
			{
				ConvertPushNotificationWebException(MonitoringDataProvider.UpdatePushNotificationSubscriptionMonitoringData, webEx);
				throw;
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (!FeatureHelper.Instance.IsKilled(SubscriptionEntitySet.emailSubscriptionsKillSwitch, "2/2/2018", "EmailNotificationSubscriptionAPI"))
				{
					Subscription result = JsonConvert.DeserializeObject<Subscription>(text);
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					return result;
				}
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				Subscription subscription2 = new Subscription(item);
				subscription2.ClientState = subscription.ClientState;
				subscription2.ExpirationDateTime = subscription.ExpirationDateTime;
				subscription2.Id = Id;
				subscription2.NotificationUrl = subscription.NotificationUrl;
				subscription2.Resource = subscription.Resource;
				return subscription2;
			}
			MonitoringData updatePushNotificationSubscriptionMonitoringData = MonitoringDataProvider.UpdatePushNotificationSubscriptionMonitoringData;
			string message = "Result is null";
			throw new GeneralFileServiceException(updatePushNotificationSubscriptionMonitoringData, exposeMessageToClient: false, isExpected: false, null, message);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void DeleteNotificationSubscription()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.DeletePushNotificationSubscriptionMonitoringData.APIName, TaggingUtilities.ReserveTag(18974427u), TaggingUtilities.ReserveTag(18974428u), TaggingUtilities.ReserveTag(18974429u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			try
			{
				string url = item.Drive.Web.Url;
				NotificationManager.DeletePushNotificationSubscription(Id, url);
			}
			catch (WebException webEx)
			{
				ConvertPushNotificationWebException(MonitoringDataProvider.DeleteSubscriptionMonitoringData, webEx);
				throw;
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AssertItem()
	{
		if (item == null)
		{
			throw new GeneralFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Request is attempting to execute in an unexpected state - no item is present.");
		}
	}
}
