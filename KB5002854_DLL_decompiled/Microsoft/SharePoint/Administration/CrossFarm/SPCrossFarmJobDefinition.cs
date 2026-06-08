using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Json;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.CrossFarm;

[Guid("C5269E43-8EE6-4225-B21F-F00F650CD19E")]
internal class SPCrossFarmJobDefinition : SPWorkItemJobDefinition
{
	private const int MaxRetryCount = 8;

	internal const string DefaultName = "SPCrossFarmJobDefinition";

	private const string CrossFarmApiEndpoint = "_api/Web/addcrossfarmmessage";

	private const string ApplicationJsonContentType = "application/json";

	private const string UrlSeperator = "/";

	internal static readonly Guid SPCrossFarmtWorkItemType;

	private static Dictionary<string, ICrossFarmMessageHandler> HandlerMap;

	private DataContractJsonSerializer requestSerializer;

	private DataContractJsonSerializer responseDeserializer;

	private static readonly Guid DisableProcessCrossFarmMessageFeature;

	private static readonly Guid MakeNullPortalUrlsAsExpectedExceptionsKillSwitch;

	private static readonly Guid SeparateQosForHandlersKillswitch;

	public override string DisplayName => SPResource.GetString("TimerJobTitleSPCrossFarmJob");

	public override string Description => SPResource.GetString("TimerJobDescriptionSPCrossFarmJob");

	public override bool AutoDeleteWorkItemWhenException => false;

	public override bool EnableBackup => true;

	static SPCrossFarmJobDefinition()
	{
		SPCrossFarmtWorkItemType = new Guid("35CCF254-DFD8-4B08-BE86-F67E7903215F");
		HandlerMap = new Dictionary<string, ICrossFarmMessageHandler>();
		DisableProcessCrossFarmMessageFeature = new Guid("1C91AF21-B15F-4731-84EA-F0B6543AB2D4");
		MakeNullPortalUrlsAsExpectedExceptionsKillSwitch = new Guid("5E7EA884-CB89-4594-ADFD-943240E196C4");
		SeparateQosForHandlersKillswitch = new Guid("0D4E6013-0758-4006-9B6C-8CE2418DBDCD");
		ICrossFarmMessageHandler instance = SPTrackedItemMessageHandler.Instance;
		HandlerMap.Add(instance.MessageType, instance);
	}

	public SPCrossFarmJobDefinition()
	{
		requestSerializer = new DataContractJsonSerializer(typeof(AddCrossFarmMessageRequest));
		responseDeserializer = new DataContractJsonSerializer(typeof(AddCrossFarmMessageResponse));
	}

	public SPCrossFarmJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
	}

	public override Guid WorkItemType()
	{
		return SPCrossFarmtWorkItemType;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		SPCrossFarmMessagePayload sPCrossFarmMessagePayload = null;
		Dictionary<string, object> properties = null;
		try
		{
			sPCrossFarmMessagePayload = SPCrossFarmMessagePayload.Deserialize(workItem.BinaryPayload);
			properties = sPCrossFarmMessagePayload.CustomInfoToLog();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(36227016u, ULSCat.msoulscat_WSS_General, ex);
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPCrossFarmJobDefinition.ProcessWorkItem", TaggingUtilities.ReserveTag(22426435u), TaggingUtilities.ReserveTag(22426436u), TaggingUtilities.ReserveTag(22426437u), SPComponentId.CrossFarm, SPFeatureId.CrossFarm_TimerJob, SPOperationId.CrossFarm_TimerJob_ProcessCrossFarmMessage, SPLogType.Engagement, properties);
		try
		{
			if (jobState != null && jobState.ShouldStop)
			{
				ULS.SendTraceTag(19539205u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The job is stopped processing as instructed by timer service.");
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22426438u), "Job state is STOP", properties);
				return false;
			}
			if (sPCrossFarmMessagePayload == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22918045u), "WorkItemMessage is NULL/Empty", properties);
				ULS.SendTraceTag(22918046u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The WorkItemMessage is NULL/Empty: WorkItemId: {1}", workItem.Id);
				workItems.DeleteWorkItem(workItem.Id);
				return true;
			}
			sPCrossFarmMessagePayload.RetryCount++;
			ULS.SendTraceTag(19539206u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Begin processing SPCrossFarm work item : {0}, {1}, {2}", workItem.Id, sPCrossFarmMessagePayload.MessageType, sPCrossFarmMessagePayload.Id);
			WriteUsageLog(TaggingUtilities.ReserveTag(22357725u), "ProcessCrossFarmMessageInJob", sPCrossFarmMessagePayload);
			string userObjectId = sPCrossFarmMessagePayload.UserObjectId;
			UserObjectTypeEnum userObjectType = sPCrossFarmMessagePayload.UserObjectType;
			if (string.IsNullOrEmpty(userObjectId))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426439u), "UserObjectId is NULL/Empty", properties);
				ULS.SendTraceTag(22390159u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The user objectId passed is NULL/Empty: {0}, WorkItemId: {1}, MessageId: {2}", userObjectId, workItem.Id, sPCrossFarmMessagePayload.Id);
				workItems.DeleteWorkItem(workItem.Id);
				return true;
			}
			string empty = string.Empty;
			empty = userObjectType switch
			{
				UserObjectTypeEnum.TargetSiteUrl => userObjectId, 
				UserObjectTypeEnum.Email => GetPortalUrlByEmail(userObjectId, workItem), 
				_ => GetPortalUrl(userObjectId, workItem), 
			};
			if (string.IsNullOrEmpty(empty))
			{
				if (!SPKillSwitch.IsActivated(MakeNullPortalUrlsAsExpectedExceptionsKillSwitch, "1/10/2018", "MakeNullPortalUrlsAsExpectedExceptionsKillSwitch"))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36227017u), "TargetURL is NULL/Empty", properties);
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426440u), "TargetURL is NULL/Empty", properties);
				}
				ULS.SendTraceTag(21233866u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to load PortalUrl for User: {0}, WorkItemId: {1}, MessageId: {2}", userObjectId, workItem.Id, sPCrossFarmMessagePayload.Id);
				UpdateRetryCountAndDeleteAfterMaxRetries(workItems, workItem, sPCrossFarmMessagePayload);
				return true;
			}
			ULS.SendTraceTag(24416418u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserObjectId, UserObjectType and PortalURL : {0}, {1}, {2}", userObjectId, userObjectType.ToString(), empty);
			if (ProcessMessage(empty, workItem.Id, workItem.SiteId, workItem.BinaryPayload, sPCrossFarmMessagePayload, sPReliabilityMonitor))
			{
				workItems.DeleteWorkItem(workItem.Id);
			}
			else
			{
				UpdateRetryCountAndDeleteAfterMaxRetries(workItems, workItem, sPCrossFarmMessagePayload);
			}
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426447u), ex2, properties);
			ULS.SendTraceTag(19539209u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarm message processing has failed with {0}", ex2.ToString());
			UpdateRetryCountAndDeleteAfterMaxRetries(workItems, workItem, sPCrossFarmMessagePayload);
		}
		return true;
	}

	private void UpdateRetryCountAndDeleteAfterMaxRetries(SPWorkItemCollection workItems, SPWorkItem workItem, SPCrossFarmMessagePayload workItemMessagePayload)
	{
		if (workItemMessagePayload.RetryCount > 8)
		{
			ULS.SendTraceTag(22918047u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarm message is being deleted after max retries, workItemId: {0}, MessageId: {1}", workItem.Id, workItemMessagePayload.Id);
			workItems.DeleteWorkItem(workItem.Id);
		}
		else
		{
			workItem.BinaryPayload = workItemMessagePayload.Serialize();
			workItem.Update();
			ULS.SendTraceTag(22918048u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarm message retry count updated, workItemId: {0}, MessageId: {1}, Retry count: {2}", workItem.Id, workItemMessagePayload.Id, workItemMessagePayload.RetryCount);
		}
	}

	private bool ProcessMessage(string targetUrl, Guid workItemId, Guid siteId, byte[] payload, SPCrossFarmMessagePayload workItemMessage, SPReliabilityMonitor monitor)
	{
		bool result = false;
		if (IsTargetSiteInLocalFarm(targetUrl))
		{
			string messageType = workItemMessage.MessageType;
			if (string.IsNullOrEmpty(messageType))
			{
				ULS.SendTraceTag(23475798u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid message type is received for SPCrossFarm work item : {0}, MessageId: {1}", workItemId, workItemMessage.Id);
				result = true;
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23475799u), "MessageType is Invalid.", workItemMessage.CustomInfoToLog());
			}
			else
			{
				HandlerMap.TryGetValue(messageType, out var value);
				if (value == null)
				{
					ULS.SendTraceTag(23475800u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "No valid handler defined for SPCrossFarm work item type : {0}, WorkItemId: {1}, MessageId: {2}", messageType, workItemId, workItemMessage.Id);
					result = true;
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23475801u), "Could not find payloadhandler.", workItemMessage.CustomInfoToLog());
				}
				else
				{
					using SPSite site = new SPSite(targetUrl);
					using (new SPServiceContextScope(SPServiceContext.GetContext(site)))
					{
						if (SPKillSwitch.IsActivated(SeparateQosForHandlersKillswitch, "3/27/2018", "SeparateQosForHandlersKillswitch"))
						{
							if (!value.ProcessMessage(workItemMessage.Id, workItemMessage.MessageContent))
							{
								monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24416419u), "Failed to send cross farm message.", workItemMessage.CustomInfoToLog());
								ULS.SendTraceTag(24416448u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to process message in local farm. MessageId: {0}", workItemMessage.Id);
							}
							else
							{
								result = true;
								monitor.Success(workItemMessage.CustomInfoToLog());
							}
						}
						else
						{
							using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPCrossFarmJobDefinition.GiveMessageToHandler", TaggingUtilities.ReserveTag(36767057u), TaggingUtilities.ReserveTag(36767058u), TaggingUtilities.ReserveTag(36767059u), SPComponentId.CrossFarm, SPFeatureId.CrossFarm_Handler, value.MessageOperationId);
							try
							{
								if (!value.ProcessMessage(workItemMessage.Id, workItemMessage.MessageContent))
								{
									sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36767060u), "Handler has returned false to process message", workItemMessage.CustomInfoToLog());
									monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36767061u), "Failed to send cross farm message.", workItemMessage.CustomInfoToLog());
									ULS.SendTraceTag(36767062u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to process message in local farm. MessageId: {0}", workItemMessage.Id);
								}
								else
								{
									result = true;
									monitor.Success(workItemMessage.CustomInfoToLog());
									sPReliabilityMonitor.Success(workItemMessage.CustomInfoToLog());
									FireCrossFarmMessageLatencyQosEvent(workItemMessage, SPServiceContext.Current, value.MessageLatencyOperationId);
								}
							}
							catch (Exception ex)
							{
								monitor.ExpectedFailure(TaggingUtilities.ReserveTag(36767063u), ex, workItemMessage.CustomInfoToLog());
								sPReliabilityMonitor.UnexpectedFailure(ex, workItemMessage.CustomInfoToLog());
							}
						}
					}
				}
			}
		}
		else if (!SPKillSwitch.IsActivated(DisableProcessCrossFarmMessageFeature, "11/06/2017", "DisableProcessCrossFarmMessageFeature"))
		{
			if (!SendCrossFarmMessage(targetUrl, payload, workItemMessage.Id))
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23475804u), "Failed to send cross farm message.", workItemMessage.CustomInfoToLog());
				ULS.SendTraceTag(23475805u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to send cross farm message. MessageId: {0}", workItemMessage.Id);
			}
			else
			{
				result = true;
				monitor.Success(workItemMessage.CustomInfoToLog());
			}
		}
		else
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23475806u), "Flight EnableAddCrossFarmMessageApi is disabled", workItemMessage.CustomInfoToLog());
			ULS.SendTraceTag(23475807u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Received a cross farm message. Message dropped [flight disabled]. MessageId: {0}", workItemMessage.Id);
		}
		return result;
	}

	private bool SendCrossFarmMessage(string targetSiteUrl, byte[] messagePayload, string messageId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPCrossFarmJobDefinition.SendCrossFarmMessage", TaggingUtilities.ReserveTag(22426448u), TaggingUtilities.ReserveTag(22426449u), TaggingUtilities.ReserveTag(22426450u), SPComponentId.CrossFarm, SPFeatureId.CrossFarm_TimerJob, SPOperationId.CrossFarm_TimerJob_SendCrossFarmMessage);
		try
		{
			ULS.SendTraceTag(19539210u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The job is started sending a SPCrossFarm message for {0}, MessageId: {1}", targetSiteUrl, messageId);
			if (string.IsNullOrEmpty(targetSiteUrl))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426451u), "TargetSiteUrl is NULL/Empty");
				throw new ArgumentNullException("targetSiteUrl");
			}
			string requestUriString = SPUrlUtility.CombineUrl(targetSiteUrl, "_api/Web/addcrossfarmmessage");
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			httpWebRequest.ContentType = "application/json";
			httpWebRequest.Accept = "application/json";
			httpWebRequest.Method = "POST";
			SPOAuth2BearerCredentials tenantCredentials = null;
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
			using (new SPServiceContextScope(context))
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					tenantCredentials = SPOAuth2BearerCredentials.Create();
				});
			}
			tenantCredentials.CrossTenant = true;
			httpWebRequest.PreAuthenticate = true;
			httpWebRequest.Headers[HttpRequestHeader.Authorization] = "Bearer";
			httpWebRequest.Credentials = tenantCredentials;
			SPCrossFarmMessagePayload sPCrossFarmMessagePayload = SPCrossFarmMessagePayload.Deserialize(messagePayload);
			messagePayload = sPCrossFarmMessagePayload.Serialize();
			string message = Convert.ToBase64String(messagePayload);
			AddCrossFarmMessageRequest crossFarmMessageRequest = GetCrossFarmMessageRequest(message);
			SerializeToRequest(crossFarmMessageRequest, httpWebRequest);
			IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(null, null);
			asyncResult.AsyncWaitHandle.WaitOne();
			using WebResponse webResponse = httpWebRequest.EndGetResponse(asyncResult);
			if (webResponse is HttpWebResponse httpWebResponse)
			{
				ULS.SendTraceTag(21547166u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition - Response received from {0} HttpStatus: {1}:{2}, MessageId: {3}", targetSiteUrl, httpWebResponse.StatusCode.ToString(), httpWebResponse.StatusDescription, messageId);
				using Stream stream = httpWebResponse.GetResponseStream();
				if (stream != null && stream.CanRead)
				{
					if (httpWebResponse.StatusCode == HttpStatusCode.OK)
					{
						sPReliabilityMonitor.Success();
						using StreamReader streamReader = new StreamReader(stream);
						string text = streamReader.ReadToEnd();
						ULS.SendTraceTag(21547169u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition - AddCrossFarmMessage returned: {0}", text);
						return true;
					}
					if (responseDeserializer.ReadObject(stream) is AddCrossFarmMessageResponse addCrossFarmMessageResponse)
					{
						ULS.SendTraceTag(21547167u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition - AddCrossFarmMessageResult = {0}", addCrossFarmMessageResponse.Result);
						if (addCrossFarmMessageResponse.Result)
						{
							sPReliabilityMonitor.Success();
						}
						else
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426452u), "Response is failure.");
						}
						return addCrossFarmMessageResponse.Result;
					}
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426453u), "Unable to read response object");
					ULS.SendTraceTag(21547168u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition - Unable to read response object");
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426455u), "Unable to read response stream.");
					ULS.SendTraceTag(21547170u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition - Unable to read response stream");
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426456u), "No response received.");
				ULS.SendTraceTag(21547171u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition no response received from {0} for MessageId: {1}", targetSiteUrl, messageId);
			}
		}
		catch (WebException ex)
		{
			if (ex.Response is HttpWebResponse { StatusCode: HttpStatusCode.NotFound })
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23638155u), ex);
				ULS.SendTraceTag(23638156u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition has failed from job for MessageId: {0} and Site: {1} with Error {2} and deleting the work item.", messageId, targetSiteUrl, ex.ToString());
				return true;
			}
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24966678u), ex);
			throw;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426457u), ex2);
			ULS.SendTraceTag(19539212u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarmJobDefinition has failed from job for MessageId: {0} and Site: {1} with Error {2}", messageId, targetSiteUrl, ex2.Message);
			throw;
		}
		sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22426458u), "Failed to send Cross farm message");
		return false;
	}

	private void SerializeToRequest(AddCrossFarmMessageRequest requestObj, HttpWebRequest webRequest)
	{
		using Stream stream = webRequest.GetRequestStream();
		requestSerializer.WriteObject(stream, requestObj);
	}

	private AddCrossFarmMessageRequest GetCrossFarmMessageRequest(string message)
	{
		AddCrossFarmMessageRequest addCrossFarmMessageRequest = new AddCrossFarmMessageRequest();
		addCrossFarmMessageRequest.MessagePayloadBase64 = message;
		return addCrossFarmMessageRequest;
	}

	private bool IsTargetSiteInLocalFarm(string targetSiteUrl)
	{
		bool result = false;
		SPSite sPSite = null;
		try
		{
			sPSite = new SPSite(targetSiteUrl);
			result = true;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(19539213u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The targetSiteUrl {0} is not in Local farm.", targetSiteUrl);
		}
		finally
		{
			sPSite?.Dispose();
		}
		return result;
	}

	private string GetPortalUrl(string userObjectId, SPWorkItem workItem)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		User val = null;
		try
		{
			using SPSite sPSite = new SPSite(workItem.SiteId);
			SPServiceContext context = SPServiceContext.GetContext(sPSite);
			using (new SPServiceContextScope(context))
			{
				DirectorySession val2 = new DirectorySession();
				Guid userId = val2.GetUserId(DirectoryObject.BuiltInSchema.Properties.PrincipalName, (object)userObjectId);
				if (userId == Guid.Empty)
				{
					ULS.SendTraceTag(21547200u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "UserId not retrieved from federated directory for UPN: '{0}'", userObjectId);
					return null;
				}
				UserRequestSchema val3 = new UserRequestSchema();
				((RequestSchema)val3).Properties.Add(User.BuiltInSchema.Properties.PortalUrl);
				val = val2.GetUser(userId, val3);
				if (val == null)
				{
					ULS.SendTraceTag(21233867u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "User not retrieved from federated directory for UPN: '{0}'", userObjectId);
					return null;
				}
				if (string.IsNullOrEmpty(val.PortalUrl))
				{
					ULS.SendTraceTag(21233868u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "User PortalUrl Property not retrieved from federated directory for UPN: '{0}', ContextSiteId: {1}, ContextSiteSubscriptionId: {2}", userObjectId, sPSite.ID, (sPSite.SiteSubscription == null) ? "SiteSubscription = (null)" : ((sPSite.SiteSubscription.Id == null) ? "SiteSubscription.Id = (null)" : sPSite.SiteSubscription.Id.Id.ToString()));
					return null;
				}
				return val.PortalUrl;
			}
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Failed to load User and Properties. userObjectId: '{0}'. Exception: '{1}'", new object[2]
			{
				userObjectId,
				ex.ToString()
			});
			ULS.SendTraceTag(21233869u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, output);
			throw;
		}
	}

	private void WriteUsageLog(uint tag, string comment, SPCrossFarmMessagePayload messagePayload)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("CrossFarmMessageId", messagePayload.Id);
		dictionary.Add("CrossFarmMessageType", messagePayload.MessageType);
		dictionary.Add("CrossFarmMessageRetryCount", messagePayload.RetryCount);
		SPReliabilityMonitorBase.WriteUsageTag(tag, comment, null, default(Guid), dictionary);
	}

	private string GetPortalUrlByEmail(string userEmailId, SPWorkItem workItem)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		User val = null;
		try
		{
			using SPSite sPSite = new SPSite(workItem.SiteId);
			SPServiceContext context = SPServiceContext.GetContext(sPSite);
			using (new SPServiceContextScope(context))
			{
				DirectorySession val2 = new DirectorySession(ClientType.CrossFarmMessagingPipeline, (DirectorySessionOptions)65536, (string)null);
				List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
				list.Add(new KeyValuePair<string, object>(((BuiltInProperties)User.BuiltInSchema.Properties).Mail, userEmailId));
				List<KeyValuePair<string, object>> list2 = list;
				UserRequestSchema val3 = new UserRequestSchema();
				((RequestSchema)val3).Properties.Add(User.BuiltInSchema.Properties.PortalUrl);
				IEnumerable<User> users = val2.GetUsers((IEnumerable<KeyValuePair<string, object>>)list2, (MatchOption)0, val3);
				if (users == null || !users.Any())
				{
					ULS.SendTraceTag(22390160u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User not retrieved from federated directory for Email: '{0}'", userEmailId);
					return null;
				}
				val = users.FirstOrDefault();
				if (string.IsNullOrEmpty(val.PortalUrl))
				{
					ULS.SendTraceTag(22390161u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "User PortalUrl Property not retrieved from federated directory for Email: '{0}', ContextSiteId: {1}, ContextSiteSubscriptionId: {2}", userEmailId, sPSite.ID, (sPSite.SiteSubscription == null) ? "SiteSubscription = (null)" : ((sPSite.SiteSubscription.Id == null) ? "SiteSubscription.Id = (null)" : sPSite.SiteSubscription.Id.Id.ToString()));
					return null;
				}
				return val.PortalUrl;
			}
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Failed to load User and Properties. userEmailId: '{0}'. Exception: '{1}'", new object[2]
			{
				userEmailId,
				ex.ToString()
			});
			ULS.SendTraceTag(22390162u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, output);
			throw;
		}
	}

	private void FireCrossFarmMessageLatencyQosEvent(SPCrossFarmMessagePayload workItemMessage, SPServiceContext serviceContext, SPOperationId operation)
	{
		TimeSpan latency = DateTime.UtcNow - workItemMessage.CreatedDateTime;
		FireLatencyQosEvent(serviceContext, latency, SPOperationId.CrossFarm_TimerJob_Latency);
		FireLatencyQosEvent(serviceContext, latency, operation);
	}

	private void FireLatencyQosEvent(SPServiceContext serviceContext, TimeSpan latency, SPOperationId operationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		NullableEnum val = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)SPComponentId.CrossFarm);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)SPFeatureId.CrossFarm_TimerJob);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)operationId);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)null);
		string text = null;
		IncomingRequestQosEvent val6 = new IncomingRequestQosEvent(val4, val, val2, val3, val5, NullableEnum.op_Implicit((Enum)null), false, text, default(Guid), default(Guid));
		SetSubscriptionAndCorrelationId(val6, serviceContext);
		((QosEventBase)val6).LatencyMs = (int)latency.TotalMilliseconds;
		((QosEventBase)val6).SetResult((QosErrorType)0, "0", 0, (string)null);
		SPLogger.LogEvent(val6, SPLogLevel.Information, "FireLatencyQosEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\CrossFarm\\SPCrossFarmJobDefinition.cs", 876);
	}

	private void SetSubscriptionAndCorrelationId(IncomingRequestQosEvent qosEvent, SPServiceContext serviceContext)
	{
		Guid siteSubscriptionId = Guid.Empty;
		_ = Guid.Empty;
		if (serviceContext != null && serviceContext.SiteSubscriptionId != null)
		{
			siteSubscriptionId = serviceContext.SiteSubscriptionId;
		}
		((QosEventBase)qosEvent).SiteSubscriptionId = siteSubscriptionId;
		((QosEventBase)qosEvent).CorrelationId = ULS.CorrelationGetVisibleID();
	}
}
