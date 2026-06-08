using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.RemoteApp;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint
{
	// Token: 0x02001373 RID: 4979
	internal class SPEventManager : ISPEventManager
	{
		// Token: 0x0600C701 RID: 50945 RVA: 0x004FF1EC File Offset: 0x004FD3EC
		public void DeleteSite(Guid siteId)
		{
			SPSite spsite = new SPSite(siteId);
			spsite.Delete(false, true);
			spsite.Dispose();
		}

		// Token: 0x0600C702 RID: 50946 RVA: 0x004FF274 File Offset: 0x004FD474
		public void FixEventReceiversForNewList(bool fAdminOperation, ref byte[] userToken, string webFullUrl, Guid listId)
		{
			SPUserToken spuserToken = new SPUserToken(userToken);
			SPSecurity.RunAsUser(spuserToken, delegate
			{
				using (SPSite spsite = new SPSite(webFullUrl))
				{
					if (fAdminOperation)
					{
						spsite.AdministratorOperationMode = true;
					}
					SPListCollection lists = spsite.OpenWeb().Lists;
					lists.FixEventReceivers(listId);
				}
			});
		}

		// Token: 0x0600C703 RID: 50947 RVA: 0x004FF2B8 File Offset: 0x004FD4B8
		public void ExecuteItemEventReceivers(ref byte[] userToken, ref Guid tranLockerId, ref object receivers, ref ItemEventReceiverParams itemEventParams, out object changedFields, out EventReceiverResult eventResult, out string errorMessage)
		{
			ULS.SendTraceTag(1878145U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Calling ExecuteItemEventReceivers() for list {0} on item {1}", new object[] { itemEventParams.guidListId, itemEventParams.iListItemId });
			changedFields = null;
			eventResult = EventReceiverResult.ContinueRequest;
			errorMessage = null;
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					using (SPItemEventProperties spitemEventProperties = new SPItemEventProperties(userToken, itemEventParams, true))
					{
						SPEventManager.InvokeEventReceivers<SPItemEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, userToken, tranLockerId, new SPEventManager.RunEventReceiver(SPEventManager.RunItemEventReceiverHelper), new SPEventManager.RunRemoteEventReceiver(SPEventManager.RunRemoteItemEventReceiverHelper), receivers, spitemEventProperties, true, SPEventReceiverOperationsType.Generic);
						this.CheckEventReceiverStatus(spitemEventProperties, out eventResult, out errorMessage);
						changedFields = ((spitemEventProperties.Status == SPEventReceiverStatus.Continue) ? spitemEventProperties.ArrayOfChangedProperties() : null);
					}
				}
			}
		}

		// Token: 0x0600C704 RID: 50948 RVA: 0x004FF3AC File Offset: 0x004FD5AC
		public void EnqueueItemEventReceivers(ref byte[] userToken, ref object receivers, ref ItemEventReceiverParams itemEventParams)
		{
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					try
					{
						SPItemEventProperties spitemEventProperties = new SPItemEventProperties(userToken, itemEventParams, false);
						this.EnqueueItemEventReceivers(ref userToken, ref receivers, spitemEventProperties, SPEventReceiverOperationsType.Generic);
					}
					catch (Exception ex)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "EnqueueItemEventReceivers exception: {0}).", new object[] { ex.Message });
						ULS.SendTraceTag(1599302U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
					}
				}
			}
		}

		// Token: 0x0600C705 RID: 50949 RVA: 0x004FF444 File Offset: 0x004FD644
		private void EnqueueItemEventReceivers(ref byte[] userToken, ref object receivers, SPItemEventProperties properties, SPEventReceiverOperationsType operationsType)
		{
			bool flag = false;
			SPEventManager.EventCallbackData<SPItemEventProperties> eventCallbackData = new SPEventManager.EventCallbackData<SPItemEventProperties>(userToken, new SPEventManager.RunEventReceiver(SPEventManager.RunItemEventReceiverHelper), new SPEventManager.RunRemoteEventReceiver(SPEventManager.RunRemoteItemEventReceiverHelper), receivers, properties);
			try
			{
				if (operationsType == SPEventReceiverOperationsType.Generic)
				{
					flag = SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(SPEventManager.HandleEventCallback<SPItemEventReceiver, SPItemEventProperties>), eventCallbackData);
				}
				else if (operationsType == SPEventReceiverOperationsType.ServiceAppRequest)
				{
					eventCallbackData.OperationsType = SPEventReceiverOperationsType.ServiceAppRequest;
					flag = SPThreadPool.QueueUserWorkItemWithCurrentContext(new WaitCallback(SPEventManager.HandleEventCallback<SPItemEventReceiver, SPItemEventProperties>), eventCallbackData, new SPUserToken(userToken));
				}
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "EnqueueItemEventReceivers exception: {0}).", new object[] { ex.Message });
				ULS.SendTraceTag(1593504U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
			}
			if (flag)
			{
				SPEventManager.AddPostQueueTrack();
			}
		}

		// Token: 0x0600C706 RID: 50950 RVA: 0x004FF508 File Offset: 0x004FD708
		internal void EnqueueItemEventReceivers(byte[] userToken, SPEventReceiverDefinition[] receivers, SPItemEventProperties itemEventProps, SPEventReceiverOperationsType operationsType)
		{
			if (receivers == null)
			{
				throw new ArgumentNullException("receivers");
			}
			object[,] array = new object[16, receivers.Length];
			for (int i = 0; i < receivers.Length; i++)
			{
				SPEventReceiverDefinition speventReceiverDefinition = receivers[i];
				array[0, i] = speventReceiverDefinition.UrlWithAppIdentifier;
				array[1, i] = speventReceiverDefinition.Assembly;
				array[2, i] = speventReceiverDefinition.Class;
				array[3, i] = speventReceiverDefinition.SolutionId.ToByteArray();
				array[4, i] = speventReceiverDefinition.Data;
				array[5, i] = speventReceiverDefinition.SolutionHash;
				array[6, i] = speventReceiverDefinition.SolutionValidatorsHash;
				array[7, i] = speventReceiverDefinition.SolutionValidationErrorUrl;
				array[8, i] = speventReceiverDefinition.SolutionValidationErrorMessage;
				array[9, i] = speventReceiverDefinition.Id.ToByteArray();
				array[10, i] = speventReceiverDefinition.ContextType.ToByteArray();
				array[11, i] = speventReceiverDefinition.ContextEventType.ToByteArray();
				array[12, i] = speventReceiverDefinition.ContextId.ToByteArray();
				array[13, i] = speventReceiverDefinition.ContextObjectId.ToByteArray();
				array[14, i] = speventReceiverDefinition.ContextCollectionId.ToByteArray();
				array[15, i] = speventReceiverDefinition.UrlUse;
			}
			object obj = array;
			this.EnqueueItemEventReceivers(ref userToken, ref obj, itemEventProps, operationsType);
		}

		// Token: 0x0600C707 RID: 50951 RVA: 0x004FF680 File Offset: 0x004FD880
		internal void EnqueueEntityInstanceEventReceivers(SPUserToken userToken, string[] receiverUrls, SPEntityInstanceEventProperties entityEventProps)
		{
			if (receiverUrls == null)
			{
				throw new ArgumentNullException("receiverUrls");
			}
			bool flag = false;
			object[,] array = new object[16, receiverUrls.Length];
			for (int i = 0; i < receiverUrls.Length; i++)
			{
				array[0, i] = receiverUrls[i];
			}
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					SPEventManager.EventCallbackData<SPEntityInstanceEventProperties> eventCallbackData = new SPEventManager.EventCallbackData<SPEntityInstanceEventProperties>(userToken.BinaryToken, null, new SPEventManager.RunRemoteEventReceiver(SPEventManager.RunRemoteEntityInstanceEventReceiver), array, entityEventProps);
					try
					{
						flag = SPThreadPool.QueueUserWorkItemWithCurrentContext(new WaitCallback(SPEventManager.HandleEventCallback<SPEntityInstanceEventReceiver, SPEntityInstanceEventProperties>), eventCallbackData, userToken);
					}
					catch (Exception ex)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "EnqueueEntityInstanceEventReceivers exception: {0}).", new object[] { ex.Message });
						ULS.SendTraceTag(1942616U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
					}
				}
			}
			if (flag)
			{
				SPEventManager.AddPostQueueTrack();
			}
		}

		// Token: 0x0600C708 RID: 50952 RVA: 0x004FF770 File Offset: 0x004FD970
		internal static bool RunEmailEventReceiverHelper(object receiver, SPEventManager.SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
		{
			SPEmailEventProperties spemailEventProperties = (SPEmailEventProperties)properties;
			spemailEventProperties.EmailMessage.MessageStream.Seek(0L, SeekOrigin.Begin);
			(receiver as SPEmailEventReceiver).EmailReceived(spemailEventProperties.List, spemailEventProperties.EmailMessage, receiverData);
			return false;
		}

		// Token: 0x0600C709 RID: 50953 RVA: 0x004FF7B4 File Offset: 0x004FD9B4
		internal static bool RunItemEventReceiverDirect(string assembly, string classname, Guid solutionId, SPItemEventProperties properties, SPEventContext context, string receiverData, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage)
		{
			SPItemEventReceiver spitemEventReceiver = null;
			SPEventManager.SPUserCodeInfo spuserCodeInfo = new SPEventManager.SPUserCodeInfo(assembly, classname, solutionId, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, Guid.Empty);
			if (solutionId == Guid.Empty)
			{
				string text;
				spitemEventReceiver = SPEventManager.LoadEventReceiver<SPItemEventReceiver>(assembly, classname, out text);
			}
			SPEventManager.RunItemEventReceiver(spitemEventReceiver, spuserCodeInfo, properties, context, receiverData);
			return properties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C70A RID: 50954 RVA: 0x004FF8CC File Offset: 0x004FDACC
		private static void RunEventReceiverOutProc(SPEventManager.SPUserCodeInfo userCodeInfo, SPEventPropertiesBase properties)
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.MarshalOnDemand = false;
			SPUserCodeEventHandlerExecutionContext context = new SPUserCodeEventHandlerExecutionContext();
			context.AssemblyName = userCodeInfo.assembly;
			context.TypeName = userCodeInfo.classname;
			context.SetEventProperties(properties);
			context.TranLockId = userCodeInfo.tranLockId;
			context.SolutionId = userCodeInfo.solutionId;
			context.SolutionHash = userCodeInfo.solutionHash;
			context.SolutionValidatorsHash = userCodeInfo.solutionValidatorsHash;
			context.SolutionValidationErrorUrl = userCodeInfo.solutionValidationErrorUrl;
			context.SolutionValidationErrorMessage = userCodeInfo.solutionValidationErrorMessage;
			Guid siteId = properties.SiteId;
			ULS.SendTraceTag(2375684U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Run out-proc event receiver: Event type = [{0}], Solution ID = [{1}], Event receiver assembly = [{2}], Event receiver class = [{3}]", new object[]
			{
				properties.EventType,
				context.SolutionId,
				(context.AssemblyName == null) ? "<null>" : context.AssemblyName,
				(context.TypeName == null) ? "<null>" : context.TypeName
			});
			EventResults result = new EventResults(SPEventReceiverStatus.CancelWithError);
			SecurityContext.RunAsProcess(delegate
			{
				object obj = null;
				using (SPSite spsite = new SPSite(siteId))
				{
					try
					{
						obj = SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeEventHandlerWrapper), spsite, context);
					}
					catch (Exception ex)
					{
						if (!SPManager.PeekIsUpgradeRunning())
						{
							throw;
						}
						SPUserCodeTracing.SendTraceTag(3224978U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Microsoft.SharePoint.Upgrade.SPManager.PeekIsUpgradeRunning()=true. Ignoring exception: {0}", new object[] { ex.ToString() });
						result.Status = SPEventReceiverStatus.Continue;
					}
				}
				if (obj != null)
				{
					result = SPUserCodeExecutionManager.Deserialize<EventResults>((byte[])obj);
				}
			});
			ULS.SendTraceTag(2375685U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Returned from out-proc event receiver: Status = [{0}], ErrorMessage = [{1}], RedirectUrl = [{2}]", new object[]
			{
				result.Status,
				(result.ErrorMessage == null) ? "<null>" : result.ErrorMessage,
				(result.RedirectUrl == null) ? "<null>" : result.RedirectUrl
			});
			properties.Status = result.Status;
			properties.ErrorMessage = result.ErrorMessage;
			properties.RedirectUrl = result.RedirectUrl;
			SPItemEventProperties spitemEventProperties = properties as SPItemEventProperties;
			if (spitemEventProperties != null && result.ChangedProperties != null && result.ChangedProperties.Count > 0)
			{
				IDictionaryEnumerator enumerator = result.ChangedProperties.GetEnumerator();
				while (enumerator.MoveNext())
				{
					spitemEventProperties.AfterProperties[(string)enumerator.Key] = enumerator.Value;
				}
			}
		}

		// Token: 0x0600C70B RID: 50955 RVA: 0x004FFB50 File Offset: 0x004FDD50
		internal static void ParseUrlAppIdentifier(SPWeb web, string url, out string receiverUrl, out string receiverAppIdentifier)
		{
			SPEventManager.ParseUrlAppIdentifier(url, out receiverUrl, out receiverAppIdentifier);
			if (receiverUrl != null && receiverUrl.StartsWith("~remoteAppUrl", StringComparison.Ordinal) && web != null && web.IsAppWeb && web.RemoteAppUrl != null)
			{
				string text = receiverUrl;
				receiverUrl = web.RemoteAppUrl.AbsoluteUri.TrimEnd(new char[] { '/' }) + receiverUrl.Substring("~remoteAppUrl".Length);
				string text2 = string.Format(CultureInfo.InvariantCulture, "The receiver url {0} has been changed to {1}.", new object[] { text, receiverUrl });
				ULS.SendTraceTag(1120226U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text2);
			}
		}

		// Token: 0x0600C70C RID: 50956 RVA: 0x004FFC08 File Offset: 0x004FDE08
		internal static void ParseUrlAppIdentifier(string url, out string receiverUrl, out string receiverAppIdentifier)
		{
			SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(url);
			receiverUrl = spfieldUrlValue.Url;
			receiverAppIdentifier = ((spfieldUrlValue.Url == spfieldUrlValue.Description || string.IsNullOrEmpty(spfieldUrlValue.Description)) ? null : spfieldUrlValue.Description);
		}

		// Token: 0x0600C70D RID: 50957 RVA: 0x004FFC50 File Offset: 0x004FDE50
		private static SPRemoteEventResult CallRemoteEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPWeb web, Guid siteId, SPUserToken userToken, string url, SPRemoteEventProperties properties)
		{
			string text;
			string text2;
			SPEventManager.ParseUrlAppIdentifier(web, url, out text, out text2);
			return SPEventManager.CallRemoteEventReceiver(remoteCallType, siteId, userToken, text, text2, properties);
		}

		// Token: 0x0600C70E RID: 50958 RVA: 0x004FFC78 File Offset: 0x004FDE78
		private static SPRemoteEventResult CallRemoteEventReceiver(SPRemoteEventReceiverCallType remoteCallType, Guid siteId, SPUserToken userToken, string receiverUrl, string receiverAppIdentifier, SPRemoteEventProperties properties)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Calling the remote event receiver url {0} with app identifier {1}. Event type = [{2}]", new object[]
			{
				receiverUrl,
				string.IsNullOrEmpty(receiverAppIdentifier) ? "<null>" : receiverAppIdentifier,
				Enum.GetName(typeof(SPRemoteEventType), properties.EventType)
			});
			ULS.SendTraceTag(4568993U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, text);
			string text2 = string.Format(CultureInfo.InvariantCulture, "Remote Event Receiver [{2}][{0}][{1}]", new object[] { receiverUrl, receiverAppIdentifier, properties.EventType });
			IDisposable disposable;
			if (SPEventPropertiesBase.IsEventTypeForItem(properties.EventType))
			{
				disposable = SPMonitoredScopeFactory.Create(4568994U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, text2, (SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags)3, new ISPScopedPerformanceMonitor[]
				{
					new SPClaimsCounter(),
					new SPSqlQueryCounter(0),
					new SPRequestUsageCounter(0),
					new SPServiceCallCounter(0),
					new SPMemoryCounter(0L),
					new SPCPUCycleCounter(0L),
					new SPDistributedCacheCounter(0),
					new SPExecutionTimeCounter(100U)
				});
			}
			else
			{
				disposable = SPMonitoredScopeFactory.Create(4568995U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, text2, (SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags)3, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(3),
					new SPRequestUsageCounter(3),
					new SPServiceCallCounter(3),
					new SPMemoryCounter(0L),
					new SPCPUCycleCounter(0L),
					new SPDistributedCacheCounter(3),
					new SPExecutionTimeCounter(500U)
				});
			}
			SPRemoteEventResult spremoteEventResult;
			using (disposable)
			{
				spremoteEventResult = SPEventManager.MakeRemoteEventReceiverCall(remoteCallType, siteId, userToken, receiverUrl, receiverAppIdentifier, properties);
			}
			if (spremoteEventResult == null)
			{
				spremoteEventResult = new SPRemoteEventResult();
				spremoteEventResult.Status = SPRemoteEventServiceStatus.Continue;
				if (remoteCallType == SPRemoteEventReceiverCallType.TwoWay)
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "Calling the remote event receiver url {0} with app id {1} returned a null result.", new object[]
					{
						receiverUrl,
						string.IsNullOrEmpty(receiverAppIdentifier) ? "<null>" : receiverAppIdentifier
					});
					ULS.SendTraceTag(595554U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, text3);
				}
			}
			return spremoteEventResult;
		}

		// Token: 0x0600C70F RID: 50959 RVA: 0x004FFE9C File Offset: 0x004FE09C
		private static SPRemoteEventResult MakeRemoteEventReceiverCall(SPRemoteEventReceiverCallType remoteCallType, Guid siteId, SPUserToken userToken, string receiverUrl, string receiverAppIdentifier, SPRemoteEventProperties properties)
		{
			SPRemoteEventResult spremoteEventResult = null;
			EndpointAddress endpointAddress = new EndpointAddress(receiverUrl);
			BasicHttpBinding basicHttpBinding;
			try
			{
				basicHttpBinding = new BasicHttpBinding("RemoteEventService");
			}
			catch (KeyNotFoundException)
			{
				basicHttpBinding = new BasicHttpBinding();
				SPRemoteEventServiceSettings remoteEventServiceSettings = SPWebService.ContentService.RemoteEventServiceSettings;
				basicHttpBinding.CloseTimeout = remoteEventServiceSettings.CloseTimeout;
				basicHttpBinding.OpenTimeout = remoteEventServiceSettings.OpenTimeout;
				basicHttpBinding.ReceiveTimeout = remoteEventServiceSettings.ReceiveTimeout;
				basicHttpBinding.SendTimeout = remoteEventServiceSettings.SendTimeout;
			}
			basicHttpBinding.Name = "BasicHttpBinding_IRemoteApp";
			basicHttpBinding.HostNameComparisonMode = HostNameComparisonMode.StrongWildcard;
			Uri uri = new Uri(receiverUrl);
			basicHttpBinding.Security.Mode = ((uri.Scheme == "https") ? BasicHttpSecurityMode.Transport : BasicHttpSecurityMode.None);
			using (RemoteEventServiceClient remoteEventServiceClient = new RemoteEventServiceClient(basicHttpBinding, endpointAddress))
			{
				using (new OperationContextScope(remoteEventServiceClient.InnerChannel))
				{
					SPEventManager.SetContextTokenInProperties(properties, siteId, userToken, receiverUrl, receiverAppIdentifier);
					SPEventManager.SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-ContextToken", properties.ContextToken);
					SPEventManager.SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-CorrelationId", properties.CorrelationId.ToString());
					SPEventManager.SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-ErrorCode", properties.ErrorCode);
					if (!SPKillSwitch.IsActivated(SPEventManager.EncodeErrorMessageKillswitch, "6/2/2017", "MakeRemoteEventReceiverCall_EncodeErrorMessage"))
					{
						try
						{
							SPEventManager.SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-ErrorMessage", properties.ErrorMessage);
						}
						catch (ArgumentException)
						{
							SPEventManager.SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-ErrorMessage", string.Empty);
						}
						byte[] bytes = Encoding.UTF8.GetBytes(properties.ErrorMessage);
						string text = HttpServerUtility.UrlTokenEncode(bytes);
						SPEventManager.SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-EncodedErrorMessage", text);
					}
					else
					{
						SPEventManager.SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-ErrorMessage", properties.ErrorMessage);
					}
					SPEventManager.SetTcpKeepAlive(uri, true, 15000, 20000);
					try
					{
						if (remoteCallType == SPRemoteEventReceiverCallType.TwoWay)
						{
							spremoteEventResult = remoteEventServiceClient.ProcessEvent(properties);
						}
						else if (remoteCallType == SPRemoteEventReceiverCallType.OneWay)
						{
							remoteEventServiceClient.ProcessOneWayEvent(properties);
						}
						else
						{
							ULS.SendTraceTag(1434566U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Unexpected, "Remote receiver call type SPRemoteEventReceiverCallType.Skip is not expected.");
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2408544U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Calling remote event receiver failed. URL = [{0}], App Identifier = [{1}], Event Type = [{2}], Exception = [{3}] ", new object[]
						{
							receiverUrl,
							string.IsNullOrEmpty(receiverAppIdentifier) ? "<null>" : receiverAppIdentifier,
							properties.EventType,
							ex.Message
						});
						SPEventManager.SaveEventExecutionException(ex);
						throw;
					}
				}
			}
			return spremoteEventResult;
		}

		// Token: 0x0600C710 RID: 50960 RVA: 0x00500180 File Offset: 0x004FE380
		private static void SetContextTokenInProperties(SPRemoteEventProperties properties, Guid siteId, SPUserToken userToken, string receiverUrl, string receiverAppIdentifier)
		{
			if (siteId != Guid.Empty && !string.IsNullOrEmpty(receiverAppIdentifier) && userToken != null)
			{
				string text = "";
				using (SPSite spsite = new SPSite(siteId, userToken))
				{
					try
					{
						if (SPSecurity.SPAppAllowRunAsSystemAccountScope.AllowRunAsSystemAccount && userToken.IsSystemAccount && SPAppLifecycleEventCalloutTask.IsAppLifecycleEvent(properties.EventType))
						{
							ULS.SendTraceTag(4063261U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "User is system account and the event is a lifecycle event. Calling SPSecurityContext.GetSecurityTokenInElevatedMode()");
							string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(receiverAppIdentifier);
							text = SPServerToAppServerAccessTokenManager.GetSecurityTokenInElevatedMode(clientIdFromAppPrincipalEncodedClaim, new Uri(receiverUrl), SPApplicationContextAccessTokenType.RemoteEventReceiverAppToken);
						}
						else
						{
							ULS.SendTraceTag(4063262U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Valid user is present. Calling SPServerToAppServerAccessTokenManager.GetAccessToken() from the user context");
							text = SPServerToAppServerAccessTokenManager.GetAccessToken(SPServiceContext.GetContext(spsite), receiverAppIdentifier, new Uri(receiverUrl), SPApplicationContextAccessTokenType.RemoteEventReceiverAppToken, userToken);
						}
					}
					catch (Exception ex)
					{
						string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "GetContextTokenFailed", new object[] { receiverUrl });
						properties.ErrorCode = SPRemoteEventReceiverErrorCode.GetContextTokenError.ToString();
						Exception ex2;
						properties.ErrorMessage = Microsoft.SharePoint.Utilities.SPUtility.GetErrorMessageFromException(ex, false, @string, out ex2);
					}
				}
				properties.ContextToken = text;
				ULS.SendTraceTag(2359306U, ULSCat.msoulscat_WSS_DevEvents, string.IsNullOrEmpty(properties.ErrorCode) ? ULSTraceLevel.Verbose : ULSTraceLevel.High, "ContextToken = [{0}], ErrorCode = [{1}], ErrorMessage = [{2}]", new object[] { properties.ContextToken, properties.ErrorCode, properties.ErrorMessage });
			}
		}

		// Token: 0x0600C711 RID: 50961 RVA: 0x005002F8 File Offset: 0x004FE4F8
		private static void SetHttpHeaderMessageProperty(OperationContext operationContext, string propertyName, string propertyValue)
		{
			HttpRequestMessageProperty httpRequestMessageProperty = null;
			object obj;
			if (operationContext.OutgoingMessageProperties.TryGetValue(HttpRequestMessageProperty.Name, out obj))
			{
				httpRequestMessageProperty = obj as HttpRequestMessageProperty;
			}
			if (httpRequestMessageProperty == null)
			{
				httpRequestMessageProperty = new HttpRequestMessageProperty();
			}
			httpRequestMessageProperty.Headers.Add(propertyName, propertyValue);
			operationContext.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = httpRequestMessageProperty;
		}

		// Token: 0x0600C712 RID: 50962 RVA: 0x0050034C File Offset: 0x004FE54C
		private static void SetTcpKeepAlive(Uri address, bool enabled, int keepAliveTime, int keepAliveInterval)
		{
			try
			{
				ServicePoint servicePoint = ServicePointManager.FindServicePoint(address);
				if (servicePoint != null)
				{
					servicePoint.SetTcpKeepAlive(enabled, keepAliveTime, keepAliveInterval);
				}
				else
				{
					ULS.SendTraceTag(19722260U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Unexpected, "ServicePointManager.FindServicePoint returned null, so there is no ServicePoint to set a TCP keepalive");
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(19722261U, ULSCat.msoulscat_WSS_DevEvents, ex, "Caught Exception attempting to set the TCP keepalive on the connection.", new object[0]);
			}
		}

		// Token: 0x0600C713 RID: 50963 RVA: 0x005003B4 File Offset: 0x004FE5B4
		private static bool RunItemEventReceiverHelper(object receiver, SPEventManager.SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
		{
			SPItemEventReceiver spitemEventReceiver = (SPItemEventReceiver)receiver;
			SPItemEventProperties spitemEventProperties = (SPItemEventProperties)properties;
			bool hasClosedWeb = spitemEventProperties.HasClosedWeb;
			ULS.SendTraceTag(2188433U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event type = [{0}], Solution ID = [{1}], Event receiver assembly = [{2}], Event receiver class = [{3}], Site subscription ID = [{4}]", new object[]
			{
				spitemEventProperties.EventType,
				userCodeInfo.solutionId,
				(spitemEventReceiver == null) ? "<null>" : spitemEventReceiver.GetType().Assembly.FullName,
				(spitemEventReceiver == null) ? "<null>" : spitemEventReceiver.GetType().FullName,
				(spitemEventProperties.Site == null || spitemEventProperties.Site.SiteSubscription == null) ? Guid.Empty : spitemEventProperties.Site.SiteSubscription.Id.Id
			});
			SPEventManager.RunItemEventReceiver(spitemEventReceiver, userCodeInfo, spitemEventProperties, context, receiverData);
			if (!hasClosedWeb && spitemEventProperties.HasClosedWeb)
			{
				ULS.SendTraceTag(1958921U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "An open web was closed in event receiver {0}.", new object[] { spitemEventReceiver.GetType().FullName });
			}
			return spitemEventProperties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C714 RID: 50964 RVA: 0x005004D0 File Offset: 0x004FE6D0
		private static void RunItemEventReceiver(SPItemEventReceiver receiver, SPEventManager.SPUserCodeInfo userCodeInfo, SPItemEventProperties properties, SPEventContext context, string receiverData)
		{
			properties.SetReceiverData(receiverData);
			properties.SetReceiverContext(context);
			if (receiver != null)
			{
				SPEventUtility.RunItemEventReceiverInProc(receiver, properties);
			}
			else if (userCodeInfo.solutionId != Guid.Empty && !properties.IsRestrictedList)
			{
				SPEventManager.RunEventReceiverOutProc(userCodeInfo, properties);
			}
			ULS.SendTraceTag(7168353U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event receiver returned status {0}.", new object[] { properties.Status });
		}

		// Token: 0x0600C715 RID: 50965 RVA: 0x00500548 File Offset: 0x004FE748
		private static bool RunRemoteItemEventReceiverHelper(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties)
		{
			SPItemEventProperties spitemEventProperties = (SPItemEventProperties)properties;
			ULS.SendTraceTag(2188434U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event type = [{0}], Remote event service = [{1}], Site subscription ID = [{2}]", new object[]
			{
				spitemEventProperties.EventType,
				receiverUrl,
				(spitemEventProperties.Site == null || spitemEventProperties.Site.SiteSubscription == null) ? Guid.Empty : spitemEventProperties.Site.SiteSubscription.Id.Id
			});
			SPEventManager.RunRemoteItemEventReceiver(remoteCallType, userToken, receiverUrl, spitemEventProperties);
			return spitemEventProperties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C716 RID: 50966 RVA: 0x005005DC File Offset: 0x004FE7DC
		private static void RunRemoteItemEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, SPItemEventProperties properties)
		{
			SPRemoteEventProperties spremoteEventProperties = new SPRemoteEventProperties();
			SPRemoteItemEventProperties spremoteItemEventProperties = new SPRemoteItemEventProperties();
			spremoteItemEventProperties.WebUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.WebPath);
			spremoteItemEventProperties.ListId = properties.ListId;
			spremoteItemEventProperties.ListTitle = properties.ListTitle;
			spremoteItemEventProperties.ListItemId = properties.ListItemId;
			spremoteItemEventProperties.Versionless = properties.Versionless;
			spremoteItemEventProperties.UserDisplayName = properties.UserDisplayName;
			spremoteItemEventProperties.UserLoginName = properties.UserLoginName;
			spremoteItemEventProperties.IsBackgroundSave = properties.IsBackgroundSave;
			spremoteItemEventProperties.CurrentUserId = properties.CurrentUserId;
			spremoteItemEventProperties.BeforeUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.BeforePath);
			spremoteItemEventProperties.AfterUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.AfterPath);
			ReadOnlyCollection<byte> externalNotificationMessage = properties.ExternalNotificationMessage;
			if (externalNotificationMessage != null && externalNotificationMessage.Count > 0)
			{
				spremoteItemEventProperties.ExternalNotificationMessage = externalNotificationMessage.ToArray<byte>();
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (object obj in properties.BeforeProperties)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				dictionary.Add((string)dictionaryEntry.Key, dictionaryEntry.Value);
			}
			spremoteItemEventProperties.BeforeProperties = dictionary;
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			foreach (object obj2 in properties.AfterProperties)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				dictionary2.Add((string)dictionaryEntry2.Key, dictionaryEntry2.Value);
			}
			spremoteItemEventProperties.AfterProperties = dictionary2;
			spremoteEventProperties.EventType = (SPRemoteEventType)properties.EventType;
			spremoteEventProperties.ItemEventProperties = spremoteItemEventProperties;
			SPRemoteEventResult spremoteEventResult = SPEventManager.CallRemoteEventReceiver(remoteCallType, properties.Web, properties.SiteId, userToken, receiverUrl, spremoteEventProperties);
			properties.Status = (SPEventReceiverStatus)spremoteEventResult.Status;
			properties.ErrorMessage = spremoteEventResult.ErrorMessage;
			properties.RedirectUrl = spremoteEventResult.RedirectUrl;
			if (properties.Status == SPEventReceiverStatus.Continue && spremoteEventResult.ChangedItemProperties != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in spremoteEventResult.ChangedItemProperties)
				{
					properties.AfterProperties[keyValuePair.Key] = keyValuePair.Value;
				}
			}
		}

		// Token: 0x0600C717 RID: 50967 RVA: 0x00500844 File Offset: 0x004FEA44
		private static bool RunRemoteEntityInstanceEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties)
		{
			SPEntityInstanceEventProperties spentityInstanceEventProperties = (SPEntityInstanceEventProperties)properties;
			SPRemoteEntityInstanceEventProperties spremoteEntityInstanceEventProperties = new SPRemoteEntityInstanceEventProperties
			{
				EntityName = spentityInstanceEventProperties.EntityName,
				EntityNamespace = spentityInstanceEventProperties.EntityNamespace,
				LobSystemInstanceName = spentityInstanceEventProperties.LobSystemInstanceName,
				NotificationContext = spentityInstanceEventProperties.NotificationContext,
				NotificationMessage = spentityInstanceEventProperties.NotificationMessage.ToArray<byte>()
			};
			SPRemoteEventProperties spremoteEventProperties = new SPRemoteEventProperties();
			spremoteEventProperties.EventType = (SPRemoteEventType)spentityInstanceEventProperties.EventType;
			spremoteEventProperties.EntityInstanceEventProperties = spremoteEntityInstanceEventProperties;
			SPRemoteEventResult spremoteEventResult = SPEventManager.CallRemoteEventReceiver(remoteCallType, spentityInstanceEventProperties.Web, spentityInstanceEventProperties.SiteId, userToken, receiverUrl, spremoteEventProperties);
			spentityInstanceEventProperties.Status = (SPEventReceiverStatus)spremoteEventResult.Status;
			spentityInstanceEventProperties.ErrorMessage = spremoteEventResult.ErrorMessage;
			spentityInstanceEventProperties.RedirectUrl = spremoteEventResult.RedirectUrl;
			return spentityInstanceEventProperties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C718 RID: 50968 RVA: 0x00500908 File Offset: 0x004FEB08
		public void ExecuteListEventReceivers(ref byte[] userToken, ref Guid tranLockerId, ref object receivers, ref ListEventReceiverParams listEventParams, out EventReceiverResult eventResult, out string errorMessage)
		{
			eventResult = EventReceiverResult.ContinueRequest;
			errorMessage = null;
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					using (SPListEventProperties splistEventProperties = new SPListEventProperties(userToken, listEventParams, true))
					{
						SPEventManager.InvokeEventReceivers<SPListEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, userToken, tranLockerId, new SPEventManager.RunEventReceiver(SPEventManager.RunListEventReceiverHelper), new SPEventManager.RunRemoteEventReceiver(SPEventManager.RunRemoteListEventReceiverHelper), receivers, splistEventProperties, true, SPEventReceiverOperationsType.Generic);
						this.CheckEventReceiverStatus(splistEventProperties, out eventResult, out errorMessage);
					}
				}
			}
		}

		// Token: 0x0600C719 RID: 50969 RVA: 0x005009A8 File Offset: 0x004FEBA8
		public void EnqueueListEventReceivers(ref byte[] userToken, ref object receivers, ref ListEventReceiverParams listEventParams)
		{
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					try
					{
						SPListEventProperties splistEventProperties = new SPListEventProperties(userToken, listEventParams, false);
						this.EnqueueListEventReceivers(ref userToken, ref receivers, splistEventProperties);
					}
					catch (Exception ex)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "EnqueueListEventReceivers exception: {0}).", new object[] { ex.Message });
						ULS.SendTraceTag(1599303U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
					}
				}
			}
		}

		// Token: 0x0600C71A RID: 50970 RVA: 0x00500A40 File Offset: 0x004FEC40
		private void EnqueueListEventReceivers(ref byte[] userToken, ref object receivers, SPListEventProperties listEventProperties)
		{
			bool flag = false;
			SPEventManager.EventCallbackData<SPListEventProperties> eventCallbackData = new SPEventManager.EventCallbackData<SPListEventProperties>(userToken, new SPEventManager.RunEventReceiver(SPEventManager.RunListEventReceiverHelper), new SPEventManager.RunRemoteEventReceiver(SPEventManager.RunRemoteListEventReceiverHelper), receivers, listEventProperties);
			try
			{
				flag = SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(SPEventManager.HandleEventCallback<SPListEventReceiver, SPListEventProperties>), eventCallbackData);
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "EnqueueListEventReceivers exception: {0}).", new object[] { ex.Message });
				ULS.SendTraceTag(1593506U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
			}
			if (flag)
			{
				SPEventManager.AddPostQueueTrack();
			}
		}

		// Token: 0x0600C71B RID: 50971 RVA: 0x00500AD8 File Offset: 0x004FECD8
		private static bool RunListEventReceiverHelper(object receiver, SPEventManager.SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
		{
			SPListEventReceiver splistEventReceiver = (SPListEventReceiver)receiver;
			SPListEventProperties splistEventProperties = (SPListEventProperties)properties;
			ULS.SendTraceTag(2188435U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Solution ID = [{1}], Event receiver assembly = [{2}], Event receiver class = [{3}]", new object[]
			{
				splistEventProperties.EventType,
				userCodeInfo.solutionId,
				(splistEventReceiver == null) ? "<null>" : splistEventReceiver.GetType().Assembly.FullName,
				(splistEventReceiver == null) ? "<null>" : splistEventReceiver.GetType().FullName
			});
			SPEventManager.RunListEventReceiver(splistEventReceiver, userCodeInfo, splistEventProperties, receiverData);
			return splistEventProperties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C71C RID: 50972 RVA: 0x00500B79 File Offset: 0x004FED79
		private static void RunListEventReceiver(SPListEventReceiver receiver, SPEventManager.SPUserCodeInfo userCodeInfo, SPListEventProperties properties, string receiverData)
		{
			properties.SetReceiverData(receiverData);
			if (receiver != null)
			{
				SPEventUtility.RunListEventReceiverInProc(receiver, properties);
				return;
			}
			if (userCodeInfo.solutionId != Guid.Empty)
			{
				SPEventManager.RunEventReceiverOutProc(userCodeInfo, properties);
			}
		}

		// Token: 0x0600C71D RID: 50973 RVA: 0x00500BA8 File Offset: 0x004FEDA8
		private static bool RunRemoteListEventReceiverHelper(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties)
		{
			SPListEventProperties splistEventProperties = (SPListEventProperties)properties;
			ULS.SendTraceTag(2188436U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Remote event service = [{1}]", new object[] { splistEventProperties.EventType, receiverUrl });
			SPEventManager.RunRemoteListEventReceiver(remoteCallType, userToken, receiverUrl, splistEventProperties);
			return splistEventProperties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C71E RID: 50974 RVA: 0x00500C04 File Offset: 0x004FEE04
		private static void RunRemoteListEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, SPListEventProperties properties)
		{
			SPRemoteEventProperties spremoteEventProperties = new SPRemoteEventProperties();
			SPRemoteListEventProperties spremoteListEventProperties = new SPRemoteListEventProperties();
			spremoteListEventProperties.WebUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.WebPath);
			spremoteListEventProperties.ListId = properties.ListId;
			spremoteListEventProperties.ListTitle = properties.ListTitle;
			spremoteListEventProperties.FieldName = properties.FieldName;
			spremoteListEventProperties.FieldXml = properties.FieldXml;
			spremoteListEventProperties.TemplateId = properties.TemplateId;
			spremoteListEventProperties.FeatureId = properties.FeatureId;
			spremoteEventProperties.EventType = (SPRemoteEventType)properties.EventType;
			spremoteEventProperties.ListEventProperties = spremoteListEventProperties;
			SPRemoteEventResult spremoteEventResult = SPEventManager.CallRemoteEventReceiver(remoteCallType, properties.Web, properties.SiteId, userToken, receiverUrl, spremoteEventProperties);
			properties.Status = (SPEventReceiverStatus)spremoteEventResult.Status;
			properties.ErrorMessage = spremoteEventResult.ErrorMessage;
			properties.RedirectUrl = spremoteEventResult.RedirectUrl;
		}

		// Token: 0x0600C71F RID: 50975 RVA: 0x00500CC4 File Offset: 0x004FEEC4
		internal static SPEventReceiverStatus RunRemoteAppLifecycleEventReceiver(Guid siteId, SPUserToken userToken, string receiverUrl, string appIdentifier, SPRemoteEventType eventType, Uri hostWebFullUrl, Uri appWebFullUrl, SPAppLifecycleRemoteEventProperties lifecycleProperties)
		{
			SPRemoteAppEventProperties spremoteAppEventProperties = new SPRemoteAppEventProperties(hostWebFullUrl, appWebFullUrl, lifecycleProperties.Version, lifecycleProperties.PreviousVersion, lifecycleProperties.ProductId, lifecycleProperties.AssetId, lifecycleProperties.ContentMarket);
			SPRemoteEventResult spremoteEventResult = SPEventManager.CallRemoteEventReceiver(SPRemoteEventReceiverCallType.TwoWay, siteId, userToken, receiverUrl, appIdentifier, new SPRemoteEventProperties
			{
				EventType = eventType,
				AppEventProperties = spremoteAppEventProperties
			});
			return (SPEventReceiverStatus)spremoteEventResult.Status;
		}

		// Token: 0x0600C720 RID: 50976 RVA: 0x00500D28 File Offset: 0x004FEF28
		private static bool RunWebEventReceiverHelper(object receiver, SPEventManager.SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
		{
			SPWebEventReceiver spwebEventReceiver = (SPWebEventReceiver)receiver;
			SPWebEventProperties spwebEventProperties = (SPWebEventProperties)properties;
			ULS.SendTraceTag(2188437U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Solution ID = [{1}], Event receiver assembly = [{2}], Event receiver class = [{3}]", new object[]
			{
				spwebEventProperties.EventType,
				userCodeInfo.solutionId,
				(spwebEventReceiver == null) ? "<null>" : spwebEventReceiver.GetType().Assembly.FullName,
				(spwebEventReceiver == null) ? "<null>" : spwebEventReceiver.GetType().FullName
			});
			SPEventManager.RunWebEventReceiver(spwebEventReceiver, userCodeInfo, spwebEventProperties, receiverData);
			return spwebEventProperties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C721 RID: 50977 RVA: 0x00500DC9 File Offset: 0x004FEFC9
		private static void RunWebEventReceiver(SPWebEventReceiver receiver, SPEventManager.SPUserCodeInfo userCodeInfo, SPWebEventProperties properties, string receiverData)
		{
			properties.SetReceiverData(receiverData);
			if (receiver != null)
			{
				SPEventUtility.RunWebEventReceiverInProc(receiver, properties);
				return;
			}
			if (userCodeInfo.solutionId != Guid.Empty)
			{
				SPEventManager.RunEventReceiverOutProc(userCodeInfo, properties);
			}
		}

		// Token: 0x0600C722 RID: 50978 RVA: 0x00500DF8 File Offset: 0x004FEFF8
		private static bool RunRemoteWebEventReceiverHelper(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties)
		{
			SPWebEventProperties spwebEventProperties = (SPWebEventProperties)properties;
			ULS.SendTraceTag(2188438U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Remote event service = [{1}]", new object[] { spwebEventProperties.EventType, receiverUrl });
			SPEventManager.RunRemoteWebEventReceiver(remoteCallType, userToken, receiverUrl, spwebEventProperties);
			return spwebEventProperties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C723 RID: 50979 RVA: 0x00500E54 File Offset: 0x004FF054
		private static void RunRemoteWebEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, SPWebEventProperties properties)
		{
			SPRemoteEventProperties spremoteEventProperties = new SPRemoteEventProperties();
			SPRemoteWebEventProperties spremoteWebEventProperties = new SPRemoteWebEventProperties();
			spremoteWebEventProperties.FullUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.FullPath);
			spremoteWebEventProperties.ServerRelativeUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.ServerRelativePath);
			spremoteWebEventProperties.NewServerRelativeUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.NewServerRelativePath);
			spremoteEventProperties.EventType = (SPRemoteEventType)properties.EventType;
			spremoteEventProperties.WebEventProperties = spremoteWebEventProperties;
			SPRemoteEventResult spremoteEventResult = SPEventManager.CallRemoteEventReceiver(remoteCallType, properties.Web, properties.SiteId, userToken, receiverUrl, spremoteEventProperties);
			properties.Status = (SPEventReceiverStatus)spremoteEventResult.Status;
			properties.ErrorMessage = spremoteEventResult.ErrorMessage;
			properties.RedirectUrl = spremoteEventResult.RedirectUrl;
		}

		// Token: 0x0600C724 RID: 50980 RVA: 0x00500EF0 File Offset: 0x004FF0F0
		public void ExecuteWebEventReceivers(ref byte[] userToken, ref Guid tranLockerId, ref object receivers, ref WebEventReceiverParams webEventParams, out EventReceiverResult eventResult, out string errorMessage)
		{
			eventResult = EventReceiverResult.ContinueRequest;
			errorMessage = null;
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					using (SPWebEventProperties spwebEventProperties = new SPWebEventProperties(userToken, webEventParams, true))
					{
						SPEventManager.InvokeEventReceivers<SPWebEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, userToken, tranLockerId, new SPEventManager.RunEventReceiver(SPEventManager.RunWebEventReceiverHelper), new SPEventManager.RunRemoteEventReceiver(SPEventManager.RunRemoteWebEventReceiverHelper), receivers, spwebEventProperties, true, SPEventReceiverOperationsType.Generic);
						this.CheckEventReceiverStatus(spwebEventProperties, out eventResult, out errorMessage);
					}
				}
			}
		}

		// Token: 0x0600C725 RID: 50981 RVA: 0x00500F90 File Offset: 0x004FF190
		public void EnqueueWebEventReceivers(ref byte[] userToken, ref object receivers, ref WebEventReceiverParams webEventParams)
		{
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					try
					{
						SPWebEventProperties spwebEventProperties = new SPWebEventProperties(userToken, webEventParams, false);
						this.EnqueueWebEventReceivers(ref userToken, ref receivers, spwebEventProperties);
					}
					catch (Exception ex)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "EnqueueWebEventReceivers exception: {0}).", new object[] { ex.Message });
						ULS.SendTraceTag(1599304U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
					}
				}
			}
		}

		// Token: 0x0600C726 RID: 50982 RVA: 0x00501028 File Offset: 0x004FF228
		private void EnqueueWebEventReceivers(ref byte[] userToken, ref object receivers, SPWebEventProperties webEventProperties)
		{
			bool flag = false;
			SPEventManager.EventCallbackData<SPWebEventProperties> eventCallbackData = new SPEventManager.EventCallbackData<SPWebEventProperties>(userToken, new SPEventManager.RunEventReceiver(SPEventManager.RunWebEventReceiverHelper), new SPEventManager.RunRemoteEventReceiver(SPEventManager.RunRemoteWebEventReceiverHelper), receivers, webEventProperties);
			try
			{
				flag = SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(SPEventManager.HandleEventCallback<SPWebEventReceiver, SPWebEventProperties>), eventCallbackData);
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "EnqueueWebEventReceivers exception: {0}).", new object[] { ex.Message });
				ULS.SendTraceTag(1593536U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
			}
			if (flag)
			{
				SPEventManager.AddPostQueueTrack();
			}
		}

		// Token: 0x0600C727 RID: 50983 RVA: 0x005010C0 File Offset: 0x004FF2C0
		private static bool RunSecurityEventReceiverHelper(object receiver, SPEventManager.SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
		{
			SPSecurityEventReceiver spsecurityEventReceiver = receiver as SPSecurityEventReceiver;
			SPSecurityEventProperties spsecurityEventProperties = properties as SPSecurityEventProperties;
			ULS.SendTraceTag(2188439U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Solution ID = [{1}], Event receiver assembly = [{2}], Event receiver class = [{3}]", new object[]
			{
				spsecurityEventProperties.EventType,
				userCodeInfo.solutionId,
				(spsecurityEventReceiver == null) ? "<null>" : spsecurityEventReceiver.GetType().Assembly.FullName,
				(spsecurityEventReceiver == null) ? "<null>" : spsecurityEventReceiver.GetType().FullName
			});
			SPEventManager.RunSecurityEventReceiver(spsecurityEventReceiver, userCodeInfo, spsecurityEventProperties, receiverData);
			return spsecurityEventProperties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C728 RID: 50984 RVA: 0x00501161 File Offset: 0x004FF361
		private static void RunSecurityEventReceiver(SPSecurityEventReceiver receiver, SPEventManager.SPUserCodeInfo userCodeInfo, SPSecurityEventProperties properties, string receiverData)
		{
			properties.SetReceiverData(receiverData);
			if (receiver != null)
			{
				SPEventUtility.RunSecurityEventReceiverInProc(receiver, properties);
				return;
			}
			if (userCodeInfo.solutionId != Guid.Empty)
			{
				SPEventManager.RunEventReceiverOutProc(userCodeInfo, properties);
			}
		}

		// Token: 0x0600C729 RID: 50985 RVA: 0x00501190 File Offset: 0x004FF390
		private static bool RunRemoteSecurityEventReceiverHelper(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties)
		{
			SPSecurityEventProperties spsecurityEventProperties = (SPSecurityEventProperties)properties;
			ULS.SendTraceTag(2188440U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Remote event service = [{1}]", new object[] { spsecurityEventProperties.EventType, receiverUrl });
			SPEventManager.RunRemoteSecurityEventReceiver(remoteCallType, userToken, receiverUrl, spsecurityEventProperties);
			return spsecurityEventProperties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C72A RID: 50986 RVA: 0x005011EC File Offset: 0x004FF3EC
		private static void RunRemoteSecurityEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, SPSecurityEventProperties properties)
		{
			SPRemoteEventProperties spremoteEventProperties = new SPRemoteEventProperties();
			SPRemoteSecurityEventProperties spremoteSecurityEventProperties = new SPRemoteSecurityEventProperties(properties);
			spremoteEventProperties.EventType = (SPRemoteEventType)properties.EventType;
			spremoteEventProperties.SecurityEventProperties = spremoteSecurityEventProperties;
			SPRemoteEventResult spremoteEventResult = SPEventManager.CallRemoteEventReceiver(remoteCallType, properties.Web, properties.SiteId, userToken, receiverUrl, spremoteEventProperties);
			properties.Status = (SPEventReceiverStatus)spremoteEventResult.Status;
			properties.ErrorMessage = spremoteEventResult.ErrorMessage;
			properties.RedirectUrl = spremoteEventResult.RedirectUrl;
		}

		// Token: 0x0600C72B RID: 50987 RVA: 0x00501254 File Offset: 0x004FF454
		public void ExecuteSecurityEventReceivers(ref byte[] userToken, ref Guid tranLockerId, ref object receivers, ref SecurityEventReceiverParams securityEventParams, out EventReceiverResult eventResult, out string errorMessage)
		{
			eventResult = EventReceiverResult.ContinueRequest;
			errorMessage = null;
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					using (SPSecurityEventProperties spsecurityEventProperties = new SPSecurityEventProperties(securityEventParams, true))
					{
						SPEventManager.InvokeEventReceivers<SPSecurityEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, userToken, tranLockerId, new SPEventManager.RunEventReceiver(SPEventManager.RunSecurityEventReceiverHelper), new SPEventManager.RunRemoteEventReceiver(SPEventManager.RunRemoteSecurityEventReceiverHelper), receivers, spsecurityEventProperties, true, SPEventReceiverOperationsType.Generic);
						this.CheckEventReceiverStatus(spsecurityEventProperties, out eventResult, out errorMessage);
					}
				}
			}
		}

		// Token: 0x0600C72C RID: 50988 RVA: 0x005012F0 File Offset: 0x004FF4F0
		public void EnqueueSecurityEventReceivers(ref byte[] userToken, ref object receivers, ref SecurityEventReceiverParams securityEventParams)
		{
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					try
					{
						SPSecurityEventProperties spsecurityEventProperties = new SPSecurityEventProperties(securityEventParams, false);
						this.EnqueueSecurityEventReceivers(ref userToken, ref receivers, spsecurityEventProperties);
					}
					catch (Exception ex)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "EnqueueSecurityEventReceivers exception: {0}).", new object[] { ex.Message });
						ULS.SendTraceTag(1599305U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
					}
				}
			}
		}

		// Token: 0x0600C72D RID: 50989 RVA: 0x00501384 File Offset: 0x004FF584
		private void EnqueueSecurityEventReceivers(ref byte[] userToken, ref object receivers, SPSecurityEventProperties securityEventProperties)
		{
			bool flag = false;
			SPEventManager.EventCallbackData<SPSecurityEventProperties> eventCallbackData = new SPEventManager.EventCallbackData<SPSecurityEventProperties>(userToken, new SPEventManager.RunEventReceiver(SPEventManager.RunSecurityEventReceiverHelper), new SPEventManager.RunRemoteEventReceiver(SPEventManager.RunRemoteSecurityEventReceiverHelper), receivers, securityEventProperties);
			try
			{
				flag = SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(SPEventManager.HandleEventCallback<SPSecurityEventReceiver, SPSecurityEventProperties>), eventCallbackData);
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "EnqueueSecurityEventReceivers exception: {0}).", new object[] { ex.Message });
				ULS.SendTraceTag(1593538U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
			}
			if (flag)
			{
				SPEventManager.AddPostQueueTrack();
			}
		}

		// Token: 0x0600C72E RID: 50990 RVA: 0x0050141C File Offset: 0x004FF61C
		internal static void ExecuteWorkflowEventReceivers(ref byte[] userToken, Guid tranLockerId, object receivers, SPWorkflowEventProperties properties)
		{
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					SPEventManager.RunEventReceiver runEventReceiver = new SPEventManager.RunEventReceiver(SPWorkflowEventManager.RunWorkflowEventReceiverHelper);
					SPEventManager.InvokeEventReceivers<SPWorkflowEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, userToken, tranLockerId, runEventReceiver, null, receivers, properties, true, SPEventReceiverOperationsType.Generic);
				}
			}
		}

		// Token: 0x0600C72F RID: 50991 RVA: 0x00501470 File Offset: 0x004FF670
		internal static void EnqueueWorkflowEventReceivers(ref byte[] userToken, object receivers, SPWorkflowEventProperties properties)
		{
			using (SPEventManager.EventFiringContext eventFiringContext = SPEventManager.GetEventFiringContext())
			{
				if (eventFiringContext.AllowEventFiring)
				{
					SPEventManager.RunEventReceiver runEventReceiver = new SPEventManager.RunEventReceiver(SPWorkflowEventManager.RunWorkflowEventReceiverHelper);
					SPEventManager.EventCallbackData<SPWorkflowEventProperties> eventCallbackData = new SPEventManager.EventCallbackData<SPWorkflowEventProperties>(userToken, runEventReceiver, null, receivers, properties);
					bool flag = SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(SPEventManager.HandleEventCallback<SPWorkflowEventReceiver, SPWorkflowEventProperties>), eventCallbackData);
					if (flag)
					{
						SPEventManager.AddPostQueueTrack();
					}
				}
			}
		}

		// Token: 0x0600C730 RID: 50992 RVA: 0x005014DC File Offset: 0x004FF6DC
		private void CheckEventReceiverStatus(SPEventPropertiesBase properties, out EventReceiverResult eventResult, out string errorMessage)
		{
			switch (properties.Status)
			{
			case SPEventReceiverStatus.Continue:
				eventResult = EventReceiverResult.ContinueRequest;
				errorMessage = null;
				return;
			case SPEventReceiverStatus.CancelNoError:
				eventResult = EventReceiverResult.CancelRequestNoError;
				errorMessage = null;
				return;
			case SPEventReceiverStatus.CancelWithError:
				this.CancelWithError(properties, out eventResult, out errorMessage);
				return;
			case SPEventReceiverStatus.CancelWithRedirectUrl:
				if (SPEventManager.IsBeforeEvent(properties.EventType))
				{
					this.CancelWithError(properties, out eventResult, out errorMessage);
					this.RedirectRequest(properties.RedirectUrl);
					return;
				}
				eventResult = EventReceiverResult.ContinueRequest;
				errorMessage = null;
				return;
			default:
				eventResult = EventReceiverResult.ContinueRequest;
				errorMessage = null;
				return;
			}
		}

		// Token: 0x0600C731 RID: 50993 RVA: 0x00501550 File Offset: 0x004FF750
		private void CancelWithError(SPEventPropertiesBase properties, out EventReceiverResult eventResult, out string errorMessage)
		{
			eventResult = EventReceiverResult.CancelRequestWithError;
			errorMessage = properties.ErrorMessage;
			if (errorMessage == null)
			{
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverCancelRequest", new object[0]);
			}
		}

		// Token: 0x0600C732 RID: 50994 RVA: 0x00501578 File Offset: 0x004FF778
		private void RedirectRequest(string url)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && !string.IsNullOrEmpty(url))
			{
				Microsoft.SharePoint.Utilities.SPUtility.Redirect(url, SPRedirectFlags.Default, httpContext);
			}
		}

		// Token: 0x0600C733 RID: 50995 RVA: 0x0050159F File Offset: 0x004FF79F
		private static bool IsBeforeEvent(SPEventReceiverType eventType)
		{
			return eventType < SPEventReceiverType.ItemAdded;
		}

		// Token: 0x0600C734 RID: 50996 RVA: 0x005015AC File Offset: 0x004FF7AC
		private static void HandleEventCallback<ReceiverType, PropertiesType>(object callbackData)
		{
			int depthOfExecutingEventReceivers = SPEventManager.DepthOfExecutingEventReceivers;
			IDisposable disposable = null;
			try
			{
				SPEventManager.EventCallbackData<PropertiesType> eventCallbackData = (SPEventManager.EventCallbackData<PropertiesType>)callbackData;
				disposable = eventCallbackData.properties as IDisposable;
				SPEventManager.EventFiringDisabled = eventCallbackData.eventFiringDisabled;
				SPEventManager.DepthOfExecutingEventReceivers = eventCallbackData.depthOfExecutingEventReceivers;
				Thread.CurrentThread.CurrentCulture = eventCallbackData.culture;
				Thread.CurrentThread.CurrentUICulture = eventCallbackData.uiCulture;
				using (new SPAsyncThreadDiagnosticsContext(eventCallbackData.correlationId, eventCallbackData.ulsTraceLevel, eventCallbackData.isDeveloperDashboardEnabled))
				{
					SPEventManager.InvokeEventReceivers<ReceiverType>(SPRemoteEventReceiverCallType.OneWay, eventCallbackData.userToken, Guid.Empty, eventCallbackData.runEventReceiver, eventCallbackData.runRemoteEventReceiver, eventCallbackData.receivers, eventCallbackData.properties, false, eventCallbackData.OperationsType);
				}
			}
			finally
			{
				SPEventManager.RemovePostQueueTrack();
				SPEventManager.DepthOfExecutingEventReceivers = depthOfExecutingEventReceivers;
				if (disposable != null)
				{
					try
					{
						disposable.Dispose();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1684484722U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
					}
				}
				if (HttpContext.Current == null)
				{
					SPRequestManager.ForceDisposal();
				}
			}
		}

		// Token: 0x0600C735 RID: 50997 RVA: 0x005016D4 File Offset: 0x004FF8D4
		private static void GetWebListId(object properties, out SPWeb web, out Guid listId)
		{
			web = null;
			listId = Guid.Empty;
			SPItemEventProperties spitemEventProperties = properties as SPItemEventProperties;
			if (spitemEventProperties != null)
			{
				web = spitemEventProperties.Web;
				listId = spitemEventProperties.ListId;
				return;
			}
			SPListEventProperties splistEventProperties = properties as SPListEventProperties;
			if (splistEventProperties != null)
			{
				web = splistEventProperties.Web;
				listId = splistEventProperties.ListId;
				return;
			}
			SPWebEventProperties spwebEventProperties = properties as SPWebEventProperties;
			if (spwebEventProperties != null)
			{
				web = spwebEventProperties.Web;
				return;
			}
			SPSecurityEventProperties spsecurityEventProperties = properties as SPSecurityEventProperties;
			if (spsecurityEventProperties != null)
			{
				web = spsecurityEventProperties.Web;
				return;
			}
			SPEntityInstanceEventProperties spentityInstanceEventProperties = properties as SPEntityInstanceEventProperties;
			if (spentityInstanceEventProperties != null)
			{
				web = spentityInstanceEventProperties.Web;
			}
		}

		// Token: 0x0600C736 RID: 50998 RVA: 0x00501768 File Offset: 0x004FF968
		private static void GetAppPermissions(SPWeb web, Guid listId, Dictionary<string, bool> appPermissions)
		{
			using (new SPMonitoredScope("SPEventManager.GetAppPermissions"))
			{
				SPAppPrincipalPermissionsManager.DoesAppHaveContentPermission(web, listId, SPAppPrincipalPermissionKind.Manage, appPermissions);
			}
		}

		// Token: 0x0600C737 RID: 50999 RVA: 0x005017A8 File Offset: 0x004FF9A8
		private static Dictionary<string, bool> GetRemoteEventReceiverAppPermissions(object[,] eventReceivers, object properties)
		{
			Dictionary<string, bool> dictionary = null;
			int upperBound = eventReceivers.GetUpperBound(1);
			for (int i = 0; i <= upperBound; i++)
			{
				string text = (string)eventReceivers[0, i];
				if (!string.IsNullOrEmpty(text))
				{
					string text2;
					string text3;
					SPEventManager.ParseUrlAppIdentifier(text, out text2, out text3);
					if (text3 != null)
					{
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, bool>();
						}
						dictionary[text3] = false;
					}
				}
			}
			if (dictionary != null)
			{
				SPWeb spweb;
				Guid guid;
				SPEventManager.GetWebListId(properties, out spweb, out guid);
				SPEventManager.GetAppPermissions(spweb, guid, dictionary);
			}
			return dictionary;
		}

		// Token: 0x0600C738 RID: 51000 RVA: 0x0050181C File Offset: 0x004FFA1C
		private static bool CallingRemoteEventReceiverIsAllowed(string url, Dictionary<string, bool> remoteEventReceiverAppPermissions)
		{
			bool flag = false;
			string text;
			string text2;
			SPEventManager.ParseUrlAppIdentifier(url, out text, out text2);
			if (text2 == null)
			{
				flag = true;
			}
			else if (remoteEventReceiverAppPermissions != null)
			{
				flag = remoteEventReceiverAppPermissions[text2];
			}
			return flag;
		}

		// Token: 0x0600C739 RID: 51001 RVA: 0x00501848 File Offset: 0x004FFA48
		internal static void InvokeEventReceivers<ReceiverType>(SPRemoteEventReceiverCallType remoteCallType, byte[] userTokenBytes, Guid tranLockerId, SPEventManager.RunEventReceiver runEventReceiver, SPEventManager.RunRemoteEventReceiver runRemoteEventReceiver, object receivers, object properties, bool checkCancel, SPEventReceiverOperationsType operationsType)
		{
			SPUserToken spuserToken = new SPUserToken(userTokenBytes);
			SPEventManager.InvokeEventReceivers<ReceiverType>(remoteCallType, spuserToken, tranLockerId, runEventReceiver, runRemoteEventReceiver, receivers, properties, checkCancel, operationsType);
		}

		// Token: 0x0600C73A RID: 51002 RVA: 0x00501870 File Offset: 0x004FFA70
		internal static void InvokeEventReceivers<ReceiverType>(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, Guid tranLockerId, SPEventManager.RunEventReceiver runEventReceiver, SPEventManager.RunRemoteEventReceiver runRemoteEventReceiver, object receivers, object properties, bool checkCancel, SPEventReceiverOperationsType operationsType)
		{
			Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
			object[,] array = (object[,])receivers;
			int upperBound = array.GetUpperBound(1);
			bool flag = false;
			Dictionary<string, bool> remoteEventReceiverAppPermissions = SPEventManager.GetRemoteEventReceiverAppPermissions(array, properties);
			for (int i = 0; i <= upperBound; i++)
			{
				string text = null;
				bool eventFiringDisabled = SPEventManager.EventFiringDisabled;
				string text2 = (string)array[0, i];
				string text3 = (string)array[1, i];
				string text4 = (string)array[2, i];
				SPEventReceiverUrlUse speventReceiverUrlUse = (SPEventReceiverUrlUse)array[15, i];
				byte[] array2 = array[9, i] as byte[];
				Guid guid = ((array2 != null) ? new Guid(array2) : Guid.Empty);
				ULS.SendTraceTag(4569024U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Invoking EventReceiver - [Id: {0}]", new object[] { guid.ToString() });
				try
				{
					if (string.IsNullOrEmpty(text2) || speventReceiverUrlUse == SPEventReceiverUrlUse.DataOnly)
					{
						SPEventPropertiesBase speventPropertiesBase = properties as SPEventPropertiesBase;
						SPEventReceiverType speventReceiverType = ((speventPropertiesBase != null) ? speventPropertiesBase.EventType : SPEventReceiverType.InvalidReceiver);
						if (speventPropertiesBase != null)
						{
							speventPropertiesBase.Url = text2;
						}
						string text5 = string.Format(CultureInfo.InvariantCulture, "Event Receiver [{2}][{0}][{1}]", new object[] { text3, text4, speventReceiverType });
						bool flag2 = text3.Equals("Microsoft.SharePoint.WorkflowServices, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c") && text4.Equals("Microsoft.SharePoint.WorkflowServices.ContentSubscriptionEventReceiver");
						IDisposable disposable;
						if (SPEventPropertiesBase.IsEventTypeForItem(speventReceiverType))
						{
							disposable = SPMonitoredScopeFactory.Create(4569025U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, text5, (SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags)3, new ISPScopedPerformanceMonitor[]
							{
								new SPClaimsCounter(),
								new SPSqlQueryCounter(0),
								new SPRequestUsageCounter(0),
								new SPServiceCallCounter(0),
								new SPMemoryCounter(0L),
								new SPCPUCycleCounter(0L),
								new SPDistributedCacheCounter(0),
								new SPExecutionTimeCounter(100U)
							});
						}
						else
						{
							disposable = SPMonitoredScopeFactory.Create(4569026U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, text5, (SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags)3, new ISPScopedPerformanceMonitor[]
							{
								new SPSqlQueryCounter(3),
								new SPRequestUsageCounter(3),
								new SPServiceCallCounter(3),
								new SPMemoryCounter(0L),
								new SPCPUCycleCounter(0L),
								new SPDistributedCacheCounter(3),
								new SPExecutionTimeCounter(500U)
							});
						}
						using (disposable)
						{
							try
							{
								Interlocked.Increment(ref SPEventManager.s_runningLocalEventReceiversCount);
								SPEventManager.InvokeEventReceiver<ReceiverType>(userToken, tranLockerId, runEventReceiver, receivers, i, properties, operationsType, flag2, out flag, out text);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(7168354U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event receiver threw an exception: {0}.", new object[] { ex.ToString() });
								SPEventManager.SaveEventExecutionException(ex);
								throw;
							}
							finally
							{
								Interlocked.Decrement(ref SPEventManager.s_runningLocalEventReceiversCount);
							}
							goto IL_0311;
						}
					}
					if (remoteCallType != SPRemoteEventReceiverCallType.Skip)
					{
						if (SPEventManager.CallingRemoteEventReceiverIsAllowed(text2, remoteEventReceiverAppPermissions))
						{
							try
							{
								Interlocked.Increment(ref SPEventManager.s_runningRemoteEventReceiversCount);
								flag = runRemoteEventReceiver(remoteCallType, userToken, text2, properties);
								goto IL_0311;
							}
							finally
							{
								Interlocked.Decrement(ref SPEventManager.s_runningRemoteEventReceiversCount);
							}
						}
						ULS.SendTraceTag(2744410U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Calling '{0}' is not allowed because its app does not have the permission.", new object[] { text2 });
					}
					IL_0311:
					if (checkCancel && flag)
					{
						break;
					}
				}
				catch (SPUserCodeValidationFailedException ex2)
				{
					ULS.SendTraceTag(4995097U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "SPUserCodeValidationFailedException: Code='{0}', Message='{1}', Url='{2}'.", new object[] { ex2.ErrorCode, ex2.ValidationErrorMessage, ex2.ValidationErrorUrl });
					HttpContext httpContext = HttpContext.Current;
					if (httpContext != null && !string.IsNullOrEmpty(ex2.ValidationErrorUrl))
					{
						Microsoft.SharePoint.Utilities.SPUtility.Redirect(ex2.ValidationErrorUrl, SPRedirectFlags.Default, httpContext);
					}
					else
					{
						SPEventPropertiesBase speventPropertiesBase2 = (SPEventPropertiesBase)properties;
						speventPropertiesBase2.Status = SPEventReceiverStatus.CancelWithError;
						speventPropertiesBase2.ErrorMessage = ex2.ValidationErrorMessage;
					}
				}
				catch (Exception innerException)
				{
					string text6;
					if (string.IsNullOrEmpty(text2))
					{
						while (innerException.InnerException != null)
						{
							innerException = innerException.InnerException;
						}
						text6 = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverFailedWithException", new object[] { text4, text3 });
					}
					else
					{
						text6 = SPResource.GetString(CultureInfo.CurrentUICulture, "RemoteEventReceiverFailedWithException", new object[] { text2 });
					}
					ULS.SendTraceTag(595555U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, text6 + " " + innerException.Message);
					SPEventPropertiesBase speventPropertiesBase3 = (SPEventPropertiesBase)properties;
					speventPropertiesBase3.ErrorMessage = innerException.Message;
				}
				finally
				{
					SPEventManager.EventFiringDisabledNoTrace = eventFiringDisabled;
				}
			}
		}

		// Token: 0x0600C73B RID: 51003 RVA: 0x00501E4C File Offset: 0x0050004C
		internal static void InvokeEventReceiver<ReceiverType>(SPUserToken userToken, Guid tranLockerId, SPEventManager.RunEventReceiver runEventReceiver, object receivers, int n, object properties, SPEventReceiverOperationsType operationsType, bool isReceiverWorkflow, out bool canceled, out string error)
		{
			SPEventManager.<>c__DisplayClass8<ReceiverType> CS$<>8__locals1 = new SPEventManager.<>c__DisplayClass8<ReceiverType>();
			CS$<>8__locals1.runEventReceiver = runEventReceiver;
			CS$<>8__locals1.properties = properties;
			canceled = false;
			error = null;
			object[,] array = (object[,])receivers;
			string text = (string)array[1, n];
			string text2 = (string)array[2, n];
			Guid guid = ((array[3, n] == null) ? Guid.Empty : new Guid((byte[])array[3, n]));
			CS$<>8__locals1.data = (string)array[4, n];
			string text3 = (string)array[5, n];
			string text4 = (string)array[6, n];
			string text5 = (string)array[7, n];
			string text6 = (string)array[8, n];
			CS$<>8__locals1.context = new SPEventContext((byte[])array[9, n], (byte[])array[10, n], (byte[])array[11, n], (byte[])array[12, n], (byte[])array[13, n], (byte[])array[14, n]);
			CS$<>8__locals1.receiver = default(ReceiverType);
			CS$<>8__locals1.userCodeInfo = new SPEventManager.SPUserCodeInfo(text, text2, guid, text3, text4, text5, text6, tranLockerId);
			if (guid == Guid.Empty)
			{
				CS$<>8__locals1.receiver = SPEventManager.LoadEventReceiver<ReceiverType>(text, text2, out error);
				if (CS$<>8__locals1.receiver == null)
				{
					return;
				}
			}
			if (userToken == null || operationsType == SPEventReceiverOperationsType.ServiceAppRequest)
			{
				canceled = CS$<>8__locals1.runEventReceiver(CS$<>8__locals1.receiver, CS$<>8__locals1.userCodeInfo, CS$<>8__locals1.properties, CS$<>8__locals1.context, CS$<>8__locals1.data);
				return;
			}
			bool cancelResult = false;
			SPSecurity.RunAsUser(userToken, delegate
			{
				try
				{
					cancelResult = CS$<>8__locals1.runEventReceiver(CS$<>8__locals1.receiver, CS$<>8__locals1.userCodeInfo, CS$<>8__locals1.properties, CS$<>8__locals1.context, CS$<>8__locals1.data);
				}
				finally
				{
					if (CS$<>8__locals1.properties != null)
					{
						IDisposable disposable = CS$<>8__locals1.properties as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
			}, isReceiverWorkflow);
			canceled = cancelResult;
		}

		// Token: 0x0600C73C RID: 51004 RVA: 0x0050204C File Offset: 0x0050024C
		private static void SaveEventExecutionException(Exception ex)
		{
			if (SPEventManager.EventExceptionTrackingEnabled)
			{
				SPEventExecutionScopeData speventExecutionScopeData = SPEventExecutionScopeData.Current;
				speventExecutionScopeData.EventExecutionExceptions.Add(ex);
			}
		}

		// Token: 0x0600C73D RID: 51005 RVA: 0x00502090 File Offset: 0x00500290
		private static ReceiverType LoadEventReceiver<ReceiverType>(string assembly, string classname, out string error)
		{
			ReceiverType receiverType = default(ReceiverType);
			try
			{
				error = "";
				Assembly receiverAssembly = null;
				SecurityContext.RunAsProcess(delegate
				{
					receiverAssembly = Assembly.Load(assembly);
				});
				if (receiverAssembly != null)
				{
					Type type = receiverAssembly.GetType(classname, true, false);
					receiverType = (ReceiverType)((object)Activator.CreateInstance(type));
				}
			}
			catch (Exception ex)
			{
				error = ex.Message;
				receiverType = default(ReceiverType);
			}
			if (!string.IsNullOrEmpty(error))
			{
				ULSEvent.eventWSSEventManagerError.Send(error);
			}
			return receiverType;
		}

		// Token: 0x0600C73E RID: 51006 RVA: 0x00502144 File Offset: 0x00500344
		private static bool ValidEventReceiver<ReceiverType>(string assembly, string classname, out string error)
		{
			ReceiverType receiverType = SPEventManager.LoadEventReceiver<ReceiverType>(assembly, classname, out error);
			return receiverType != null;
		}

		// Token: 0x0600C73F RID: 51007 RVA: 0x00502168 File Offset: 0x00500368
		internal static bool ValidAssemblyForEvent(SPEventReceiverType type, string assembly, string classname, out string error)
		{
			error = "";
			if (type <= SPEventReceiverType.ItemVersionDeleted)
			{
				if (type <= SPEventReceiverType.SiteMovingFromGeoLocation)
				{
					switch (type)
					{
					case SPEventReceiverType.ItemAdding:
					case SPEventReceiverType.ItemUpdating:
					case SPEventReceiverType.ItemDeleting:
					case SPEventReceiverType.ItemCheckingIn:
					case SPEventReceiverType.ItemCheckingOut:
					case SPEventReceiverType.ItemUncheckingOut:
					case SPEventReceiverType.ItemAttachmentAdding:
					case SPEventReceiverType.ItemAttachmentDeleting:
					case SPEventReceiverType.ItemFileMoving:
					case SPEventReceiverType.ItemVersionDeleting:
						break;
					case (SPEventReceiverType)10:
						goto IL_0243;
					default:
						switch (type)
						{
						case SPEventReceiverType.FieldAdding:
						case SPEventReceiverType.FieldUpdating:
						case SPEventReceiverType.FieldDeleting:
						case SPEventReceiverType.ListAdding:
						case SPEventReceiverType.ListDeleting:
							goto IL_01FD;
						default:
							switch (type)
							{
							case SPEventReceiverType.SiteDeleting:
							case SPEventReceiverType.WebDeleting:
							case SPEventReceiverType.WebMoving:
							case SPEventReceiverType.WebAdding:
							case SPEventReceiverType.SiteMovingFromGeoLocation:
								goto IL_0208;
							case (SPEventReceiverType)205:
								goto IL_0243;
							default:
								goto IL_0243;
							}
							break;
						}
						break;
					}
				}
				else
				{
					switch (type)
					{
					case SPEventReceiverType.GroupAdding:
					case SPEventReceiverType.GroupUpdating:
					case SPEventReceiverType.GroupDeleting:
					case SPEventReceiverType.GroupUserAdding:
					case SPEventReceiverType.GroupUserDeleting:
					case SPEventReceiverType.RoleDefinitionAdding:
					case SPEventReceiverType.RoleDefinitionUpdating:
					case SPEventReceiverType.RoleDefinitionDeleting:
					case SPEventReceiverType.RoleAssignmentAdding:
					case SPEventReceiverType.RoleAssignmentDeleting:
					case SPEventReceiverType.InheritanceBreaking:
					case SPEventReceiverType.InheritanceResetting:
						goto IL_0213;
					default:
						if (type == SPEventReceiverType.WorkflowStarting)
						{
							goto IL_021E;
						}
						switch (type)
						{
						case SPEventReceiverType.ItemAdded:
						case SPEventReceiverType.ItemUpdated:
						case SPEventReceiverType.ItemDeleted:
						case SPEventReceiverType.ItemCheckedIn:
						case SPEventReceiverType.ItemCheckedOut:
						case SPEventReceiverType.ItemUncheckedOut:
						case SPEventReceiverType.ItemAttachmentAdded:
						case SPEventReceiverType.ItemAttachmentDeleted:
						case SPEventReceiverType.ItemFileMoved:
						case SPEventReceiverType.ItemFileConverted:
						case SPEventReceiverType.ItemVersionDeleted:
							break;
						default:
							goto IL_0243;
						}
						break;
					}
				}
				return SPEventManager.ValidEventReceiver<SPItemEventReceiver>(assembly, classname, out error);
			}
			if (type <= SPEventReceiverType.InheritanceReset)
			{
				switch (type)
				{
				case SPEventReceiverType.FieldAdded:
				case SPEventReceiverType.FieldUpdated:
				case SPEventReceiverType.FieldDeleted:
				case SPEventReceiverType.ListAdded:
				case SPEventReceiverType.ListDeleted:
					break;
				default:
					switch (type)
					{
					case SPEventReceiverType.SiteDeleted:
					case SPEventReceiverType.WebDeleted:
					case SPEventReceiverType.WebMoved:
					case SPEventReceiverType.WebProvisioned:
					case SPEventReceiverType.WebRestored:
						goto IL_0208;
					default:
						switch (type)
						{
						case SPEventReceiverType.GroupAdded:
						case SPEventReceiverType.GroupUpdated:
						case SPEventReceiverType.GroupDeleted:
						case SPEventReceiverType.GroupUserAdded:
						case SPEventReceiverType.GroupUserDeleted:
						case SPEventReceiverType.RoleDefinitionAdded:
						case SPEventReceiverType.RoleDefinitionUpdated:
						case SPEventReceiverType.RoleDefinitionDeleted:
						case SPEventReceiverType.RoleAssignmentAdded:
						case SPEventReceiverType.RoleAssignmentDeleted:
						case SPEventReceiverType.InheritanceBroken:
						case SPEventReceiverType.InheritanceReset:
							goto IL_0213;
						default:
							goto IL_0243;
						}
						break;
					}
					break;
				}
			}
			else if (type <= SPEventReceiverType.EntityInstanceDeleted)
			{
				switch (type)
				{
				case SPEventReceiverType.WorkflowStarted:
				case SPEventReceiverType.WorkflowPostponed:
				case SPEventReceiverType.WorkflowCompleted:
					goto IL_021E;
				default:
					switch (type)
					{
					case SPEventReceiverType.EntityInstanceAdded:
					case SPEventReceiverType.EntityInstanceUpdated:
					case SPEventReceiverType.EntityInstanceDeleted:
						return SPEventManager.ValidEventReceiver<SPEntityInstanceEventReceiver>(assembly, classname, out error);
					default:
						goto IL_0243;
					}
					break;
				}
			}
			else
			{
				if (type == SPEventReceiverType.EmailReceived)
				{
					return SPEventManager.ValidEventReceiver<SPEmailEventReceiver>(assembly, classname, out error);
				}
				if (type != SPEventReceiverType.ContextEvent)
				{
					goto IL_0243;
				}
				return true;
			}
			IL_01FD:
			return SPEventManager.ValidEventReceiver<SPListEventReceiver>(assembly, classname, out error);
			IL_0208:
			return SPEventManager.ValidEventReceiver<SPWebEventReceiver>(assembly, classname, out error);
			IL_0213:
			return SPEventManager.ValidEventReceiver<SPSecurityEventReceiver>(assembly, classname, out error);
			IL_021E:
			return SPEventManager.ValidEventReceiver<SPWorkflowEventReceiver>(assembly, classname, out error);
			IL_0243:
			return false;
		}

		// Token: 0x0600C740 RID: 51008 RVA: 0x005023BC File Offset: 0x005005BC
		internal static void WaitForPostEvents()
		{
			if (!SPSecurity.CurrentProcessIsWebServer() && SPUserCodeContext.Current.Role != SPUserCodeContextRole.WorkerProcessProxy)
			{
				int num = 0;
				while (0 < SPEventManager.m_postEventCount && num < 10)
				{
					Thread.Sleep(20);
					num++;
				}
			}
		}

		// Token: 0x0600C741 RID: 51009 RVA: 0x005023F9 File Offset: 0x005005F9
		public static bool WaitForPostEvents(TimeSpan timeOut)
		{
			return SPEventManager.m_queueTrackEvent.WaitOne(timeOut, false);
		}

		// Token: 0x0600C742 RID: 51010 RVA: 0x00502408 File Offset: 0x00500608
		private static void EnsureDataSlot(ref LocalDataStoreSlot dataSlot)
		{
			if (dataSlot == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (dataSlot == null)
					{
						dataSlot = Thread.AllocateDataSlot();
					}
				}
			}
		}

		// Token: 0x0600C743 RID: 51011 RVA: 0x00502448 File Offset: 0x00500648
		private static void EnsureTlsEventFiringDisabled()
		{
			SPEventManager.EnsureDataSlot(ref SPEventManager.m_tlsEventFiringDisabled);
		}

		// Token: 0x17003C43 RID: 15427
		// (get) Token: 0x0600C745 RID: 51013 RVA: 0x005024D0 File Offset: 0x005006D0
		// (set) Token: 0x0600C744 RID: 51012 RVA: 0x00502454 File Offset: 0x00500654
		internal static bool EventFiringDisabled
		{
			get
			{
				SPEventManager.EnsureTlsEventFiringDisabled();
				object data = Thread.GetData(SPEventManager.m_tlsEventFiringDisabled);
				return data != null && (bool)data;
			}
			set
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(2364365U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Set EventFiringDisabled to [{0}].  Stack trace: [{1}]", new object[]
					{
						value,
						Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1)
					});
				}
				else
				{
					ULS.SendTraceTag(5563351U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Set EventFiringDisabled to [{0}].", new object[] { value });
				}
				SPEventManager.EventFiringDisabledNoTrace = value;
			}
		}

		// Token: 0x17003C44 RID: 15428
		// (set) Token: 0x0600C746 RID: 51014 RVA: 0x005024FC File Offset: 0x005006FC
		private static bool EventFiringDisabledNoTrace
		{
			set
			{
				try
				{
					SPEventManager.EnsureTlsEventFiringDisabled();
					Thread.SetData(SPEventManager.m_tlsEventFiringDisabled, value);
				}
				catch (InvalidOperationException ex)
				{
					ULS.SendTraceTag(2130437U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Unexpected, "Thread.SetData throws InvalidOperationException: " + ex.Message);
				}
			}
		}

		// Token: 0x0600C747 RID: 51015 RVA: 0x00502554 File Offset: 0x00500754
		private static void EnsureTlsEventExceptionTrackingEnabled()
		{
			SPEventManager.EnsureDataSlot(ref SPEventManager.m_tlsEventExceptionTrackingEnabled);
		}

		// Token: 0x17003C45 RID: 15429
		// (get) Token: 0x0600C749 RID: 51017 RVA: 0x005025B4 File Offset: 0x005007B4
		// (set) Token: 0x0600C748 RID: 51016 RVA: 0x00502560 File Offset: 0x00500760
		internal static bool EventExceptionTrackingEnabled
		{
			get
			{
				SPEventManager.EnsureTlsEventExceptionTrackingEnabled();
				object data = Thread.GetData(SPEventManager.m_tlsEventExceptionTrackingEnabled);
				return data != null && (bool)data;
			}
			set
			{
				ULS.SendTraceTag(2417375U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Set EventExceptionTrackingEnabled to [{0}].  Stack trace: [{1}]", new object[]
				{
					value,
					Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1)
				});
				SPEventManager.EnsureTlsEventExceptionTrackingEnabled();
				Thread.SetData(SPEventManager.m_tlsEventExceptionTrackingEnabled, value);
			}
		}

		// Token: 0x0600C74A RID: 51018 RVA: 0x005025DF File Offset: 0x005007DF
		private static void EnsureTlsDepthOfExecutingEventReceivers()
		{
			SPEventManager.EnsureDataSlot(ref SPEventManager.m_tlsDepthOfExecutingEventReceivers);
		}

		// Token: 0x17003C46 RID: 15430
		// (get) Token: 0x0600C74C RID: 51020 RVA: 0x00502604 File Offset: 0x00500804
		// (set) Token: 0x0600C74B RID: 51019 RVA: 0x005025EB File Offset: 0x005007EB
		internal static int DepthOfExecutingEventReceivers
		{
			get
			{
				SPEventManager.EnsureTlsDepthOfExecutingEventReceivers();
				object data = Thread.GetData(SPEventManager.m_tlsDepthOfExecutingEventReceivers);
				return (data == null) ? 0 : ((int)data);
			}
			set
			{
				SPEventManager.EnsureTlsDepthOfExecutingEventReceivers();
				Thread.SetData(SPEventManager.m_tlsDepthOfExecutingEventReceivers, value);
			}
		}

		// Token: 0x0600C74D RID: 51021 RVA: 0x00502630 File Offset: 0x00500830
		private static bool AllowEventFiringFromWorkerProcessProxy()
		{
			bool flag;
			if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessProxy)
			{
				SPEventReceiverDepth speventReceiverDepth = CallContext.GetData(SPEventManager.CALL_CONTEXT_EVENT_DEPTH_KEY) as SPEventReceiverDepth;
				if (speventReceiverDepth == null)
				{
					speventReceiverDepth = new SPEventReceiverDepth();
					CallContext.SetData(SPEventManager.CALL_CONTEXT_EVENT_DEPTH_KEY, speventReceiverDepth);
				}
				if (6 > speventReceiverDepth.Depth)
				{
					flag = true;
					speventReceiverDepth.Depth++;
				}
				else
				{
					flag = false;
				}
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600C74E RID: 51022 RVA: 0x00502690 File Offset: 0x00500890
		private static SPEventManager.EventFiringContext GetEventFiringContext()
		{
			bool flag = true;
			bool flag2;
			if (SPEventManager.EventFiringDisabled)
			{
				flag2 = false;
			}
			else
			{
				int depthOfExecutingEventReceivers = SPEventManager.DepthOfExecutingEventReceivers;
				if (10 > depthOfExecutingEventReceivers)
				{
					flag = SPEventManager.AllowEventFiringFromWorkerProcessProxy();
					flag2 = flag;
					if (flag2)
					{
						SPEventManager.DepthOfExecutingEventReceivers = depthOfExecutingEventReceivers + 1;
					}
				}
				else
				{
					flag2 = false;
				}
			}
			ULS.SendTraceTag(2364366U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "allowEventFiring = [{0}], EventFiringDisabled = [{1}], DepthOfExecutingEventReceivers = [{2}], allowEventFiringFromWorkerProcessProxy = [{3}]", new object[]
			{
				flag2,
				SPEventManager.EventFiringDisabled,
				SPEventManager.DepthOfExecutingEventReceivers,
				flag
			});
			return new SPEventManager.EventFiringContext(flag2);
		}

		// Token: 0x0600C74F RID: 51023 RVA: 0x0050271C File Offset: 0x0050091C
		internal static void AddPostQueueTrack()
		{
			if (1 == Interlocked.Increment(ref SPEventManager.m_postEventCount))
			{
				SPEventManager.m_queueTrackEvent.Reset();
			}
		}

		// Token: 0x0600C750 RID: 51024 RVA: 0x00502736 File Offset: 0x00500936
		internal static void RemovePostQueueTrack()
		{
			if (Interlocked.Decrement(ref SPEventManager.m_postEventCount) == 0)
			{
				SPEventManager.m_queueTrackEvent.Set();
			}
		}

		// Token: 0x17003C47 RID: 15431
		// (get) Token: 0x0600C751 RID: 51025 RVA: 0x0050274F File Offset: 0x0050094F
		internal static int EventReceiverObjectSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x0600C752 RID: 51026 RVA: 0x00502754 File Offset: 0x00500954
		internal static void SetReceiverInfo(object[,] receivers, int n, SPEventReceiverDefinition receiver)
		{
			receivers[0, n] = receiver.Url;
			receivers[1, n] = receiver.Assembly;
			receivers[2, n] = receiver.Class;
			receivers[3, n] = Guid.Empty.ToByteArray();
			receivers[4, n] = receiver.Data;
			receivers[5, n] = receiver.SolutionHash;
			receivers[6, n] = receiver.SolutionValidatorsHash;
			receivers[7, n] = receiver.SolutionValidationErrorUrl;
			receivers[8, n] = receiver.SolutionValidationErrorMessage;
			receivers[9, n] = Guid.Empty.ToByteArray();
			receivers[10, n] = Guid.Empty.ToByteArray();
			receivers[11, n] = Guid.Empty.ToByteArray();
			receivers[12, n] = Guid.Empty.ToByteArray();
			receivers[13, n] = Guid.Empty.ToByteArray();
			receivers[14, n] = Guid.Empty.ToByteArray();
			receivers[15, n] = receiver.UrlUse;
		}

		// Token: 0x17003C48 RID: 15432
		// (get) Token: 0x0600C753 RID: 51027 RVA: 0x00502881 File Offset: 0x00500A81
		internal static int RunningLocalEventReceiversCount
		{
			get
			{
				return SPEventManager.s_runningLocalEventReceiversCount;
			}
		}

		// Token: 0x17003C49 RID: 15433
		// (get) Token: 0x0600C754 RID: 51028 RVA: 0x00502888 File Offset: 0x00500A88
		internal static int RunningRemoteEventReceiversCount
		{
			get
			{
				return SPEventManager.s_runningRemoteEventReceiversCount;
			}
		}

		// Token: 0x17003C4A RID: 15434
		// (get) Token: 0x0600C755 RID: 51029 RVA: 0x0050288F File Offset: 0x00500A8F
		internal static string FileSystemObjectTypePropertyName
		{
			get
			{
				return SPEventManager.s_fileSystemObjectTypePropertyName;
			}
		}

		// Token: 0x040080B8 RID: 32952
		private const int m_maxDepthOfExecutingEventReceivers = 10;

		// Token: 0x040080B9 RID: 32953
		private const int MAX_DEPTH_USERCODE_EVENTRECEIVERS = 6;

		// Token: 0x040080BA RID: 32954
		private const int m_maxCheckForPostEvents = 10;

		// Token: 0x040080BB RID: 32955
		private const int m_maxWaitForPostEventsPerCheck = 20;

		// Token: 0x040080BC RID: 32956
		private const int m_eventReceiverObjectSize = 16;

		// Token: 0x040080BD RID: 32957
		private static Guid EncodeErrorMessageKillswitch = new Guid("E835A720-6EC5-4921-B96B-BA82A5BB6FCA");

		// Token: 0x040080BE RID: 32958
		private static int s_runningLocalEventReceiversCount = 0;

		// Token: 0x040080BF RID: 32959
		private static int s_runningRemoteEventReceiversCount = 0;

		// Token: 0x040080C0 RID: 32960
		private static string s_fileSystemObjectTypePropertyName = "FileSystemObjectType";

		// Token: 0x040080C1 RID: 32961
		private static LocalDataStoreSlot m_tlsEventFiringDisabled;

		// Token: 0x040080C2 RID: 32962
		private static LocalDataStoreSlot m_tlsEventExceptionTrackingEnabled;

		// Token: 0x040080C3 RID: 32963
		private static LocalDataStoreSlot m_tlsDepthOfExecutingEventReceivers;

		// Token: 0x040080C4 RID: 32964
		private static string CALL_CONTEXT_EVENT_DEPTH_KEY = "userCodeEventDepth";

		// Token: 0x040080C5 RID: 32965
		private static int m_postEventCount;

		// Token: 0x040080C6 RID: 32966
		private static ManualResetEvent m_queueTrackEvent = new ManualResetEvent(true);

		// Token: 0x02001374 RID: 4980
		internal struct SPUserCodeInfo
		{
			// Token: 0x0600C757 RID: 51031 RVA: 0x005028D2 File Offset: 0x00500AD2
			internal SPUserCodeInfo(string assembly, string classname, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, Guid tranLockId)
			{
				this.assembly = assembly;
				this.classname = classname;
				this.solutionId = solutionId;
				this.solutionHash = solutionHash;
				this.solutionValidatorsHash = solutionValidatorsHash;
				this.solutionValidationErrorUrl = solutionValidationErrorUrl;
				this.solutionValidationErrorMessage = solutionValidationErrorMessage;
				this.tranLockId = tranLockId;
			}

			// Token: 0x040080C7 RID: 32967
			internal string assembly;

			// Token: 0x040080C8 RID: 32968
			internal string classname;

			// Token: 0x040080C9 RID: 32969
			internal Guid solutionId;

			// Token: 0x040080CA RID: 32970
			internal string solutionHash;

			// Token: 0x040080CB RID: 32971
			internal string solutionValidatorsHash;

			// Token: 0x040080CC RID: 32972
			internal string solutionValidationErrorUrl;

			// Token: 0x040080CD RID: 32973
			internal string solutionValidationErrorMessage;

			// Token: 0x040080CE RID: 32974
			internal Guid tranLockId;
		}

		// Token: 0x02001375 RID: 4981
		private class EventCallbackData<EventPropertiesType>
		{
			// Token: 0x17003C4B RID: 15435
			// (get) Token: 0x0600C758 RID: 51032 RVA: 0x00502911 File Offset: 0x00500B11
			// (set) Token: 0x0600C759 RID: 51033 RVA: 0x00502919 File Offset: 0x00500B19
			internal SPEventReceiverOperationsType OperationsType { get; set; }

			// Token: 0x0600C75A RID: 51034 RVA: 0x00502924 File Offset: 0x00500B24
			public EventCallbackData(byte[] userTokenParam, SPEventManager.RunEventReceiver runEventReceiverParam, SPEventManager.RunRemoteEventReceiver runRemoteEventReceiverParam, object receiversParam, EventPropertiesType propertiesParam)
			{
				if (userTokenParam != null)
				{
					this.userToken = new byte[userTokenParam.Length];
					userTokenParam.CopyTo(this.userToken, 0);
				}
				this.runEventReceiver = runEventReceiverParam;
				this.runRemoteEventReceiver = runRemoteEventReceiverParam;
				this.receivers = receiversParam;
				this.properties = propertiesParam;
				this.eventFiringDisabled = SPEventManager.EventFiringDisabled;
				this.depthOfExecutingEventReceivers = SPEventManager.DepthOfExecutingEventReceivers;
				this.culture = Thread.CurrentThread.CurrentCulture;
				this.uiCulture = Thread.CurrentThread.CurrentUICulture;
				SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
				this.isDeveloperDashboardEnabled = spmonitoredScope != null && spmonitoredScope.IsDeveloperDashboardEnabled;
				this.correlationId = ((spmonitoredScope == null) ? Guid.Empty : spmonitoredScope.Id);
				this.OperationsType = SPEventReceiverOperationsType.Generic;
				if (!ULS.GetOverrideTraceLevel(ref this.ulsTraceLevel))
				{
					this.ulsTraceLevel = ULSTraceLevel.Unexpected;
				}
			}

			// Token: 0x040080CF RID: 32975
			internal SPEventManager.RunEventReceiver runEventReceiver;

			// Token: 0x040080D0 RID: 32976
			internal SPEventManager.RunRemoteEventReceiver runRemoteEventReceiver;

			// Token: 0x040080D1 RID: 32977
			internal object receivers;

			// Token: 0x040080D2 RID: 32978
			internal EventPropertiesType properties;

			// Token: 0x040080D3 RID: 32979
			internal bool eventFiringDisabled;

			// Token: 0x040080D4 RID: 32980
			internal int depthOfExecutingEventReceivers;

			// Token: 0x040080D5 RID: 32981
			internal byte[] userToken;

			// Token: 0x040080D6 RID: 32982
			internal CultureInfo culture;

			// Token: 0x040080D7 RID: 32983
			internal CultureInfo uiCulture;

			// Token: 0x040080D8 RID: 32984
			internal bool isDeveloperDashboardEnabled;

			// Token: 0x040080D9 RID: 32985
			internal Guid correlationId;

			// Token: 0x040080DA RID: 32986
			internal ULSTraceLevel ulsTraceLevel;
		}

		// Token: 0x02001376 RID: 4982
		// (Invoke) Token: 0x0600C75C RID: 51036
		internal delegate bool RunEventReceiver(object receiver, SPEventManager.SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData);

		// Token: 0x02001377 RID: 4983
		// (Invoke) Token: 0x0600C760 RID: 51040
		internal delegate bool RunRemoteEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties);

		// Token: 0x02001378 RID: 4984
		private sealed class EventFiringContext : IDisposable
		{
			// Token: 0x0600C763 RID: 51043 RVA: 0x005029F3 File Offset: 0x00500BF3
			internal EventFiringContext(bool allowEventFiring)
			{
				this.m_allowEventFiring = allowEventFiring;
			}

			// Token: 0x0600C764 RID: 51044 RVA: 0x00502A02 File Offset: 0x00500C02
			private EventFiringContext()
			{
			}

			// Token: 0x17003C4C RID: 15436
			// (get) Token: 0x0600C765 RID: 51045 RVA: 0x00502A0A File Offset: 0x00500C0A
			internal bool AllowEventFiring
			{
				get
				{
					return this.m_allowEventFiring;
				}
			}

			// Token: 0x0600C766 RID: 51046 RVA: 0x00502A12 File Offset: 0x00500C12
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x0600C767 RID: 51047 RVA: 0x00502A24 File Offset: 0x00500C24
			private void Dispose(bool disposing)
			{
				if (this.m_allowEventFiring)
				{
					if (!disposing)
					{
						ULS.SendTraceTag(2428954U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Monitorable, "A valid EventFiringContext instance is being finalized. Find which code path does not disposed of it.");
					}
					SPEventManager.DepthOfExecutingEventReceivers--;
					SPEventReceiverDepth speventReceiverDepth = CallContext.GetData(SPEventManager.CALL_CONTEXT_EVENT_DEPTH_KEY) as SPEventReceiverDepth;
					if (speventReceiverDepth != null)
					{
						CallContext.SetData(SPEventManager.CALL_CONTEXT_EVENT_DEPTH_KEY, --speventReceiverDepth.Depth);
					}
					this.m_allowEventFiring = false;
				}
			}

			// Token: 0x0600C768 RID: 51048 RVA: 0x00502A98 File Offset: 0x00500C98
			~EventFiringContext()
			{
				this.Dispose(false);
			}

			// Token: 0x040080DC RID: 32988
			private bool m_allowEventFiring;
		}
	}
}
