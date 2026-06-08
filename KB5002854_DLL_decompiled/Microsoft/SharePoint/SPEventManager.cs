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
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.ApplicationServices;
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

namespace Microsoft.SharePoint;

internal class SPEventManager : ISPEventManager
{
	internal struct SPUserCodeInfo
	{
		internal string assembly;

		internal string classname;

		internal Guid solutionId;

		internal string solutionHash;

		internal string solutionValidatorsHash;

		internal string solutionValidationErrorUrl;

		internal string solutionValidationErrorMessage;

		internal Guid tranLockId;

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
	}

	private class EventCallbackData<EventPropertiesType>
	{
		internal RunEventReceiver runEventReceiver;

		internal RunRemoteEventReceiver runRemoteEventReceiver;

		internal object receivers;

		internal EventPropertiesType properties;

		internal bool eventFiringDisabled;

		internal int depthOfExecutingEventReceivers;

		internal byte[] userToken;

		internal CultureInfo culture;

		internal CultureInfo uiCulture;

		internal bool isDeveloperDashboardEnabled;

		internal Guid correlationId;

		internal ULSTraceLevel ulsTraceLevel;

		internal SPEventReceiverOperationsType OperationsType { get; set; }

		public EventCallbackData(byte[] userTokenParam, RunEventReceiver runEventReceiverParam, RunRemoteEventReceiver runRemoteEventReceiverParam, object receiversParam, EventPropertiesType propertiesParam)
		{
			if (userTokenParam != null)
			{
				userToken = new byte[userTokenParam.Length];
				userTokenParam.CopyTo(userToken, 0);
			}
			runEventReceiver = runEventReceiverParam;
			runRemoteEventReceiver = runRemoteEventReceiverParam;
			receivers = receiversParam;
			properties = propertiesParam;
			eventFiringDisabled = EventFiringDisabled;
			depthOfExecutingEventReceivers = DepthOfExecutingEventReceivers;
			culture = Thread.CurrentThread.CurrentCulture;
			uiCulture = Thread.CurrentThread.CurrentUICulture;
			SPMonitoredScope current = SPMonitoredScope.Current;
			isDeveloperDashboardEnabled = current?.IsDeveloperDashboardEnabled ?? false;
			correlationId = current?.Id ?? Guid.Empty;
			OperationsType = SPEventReceiverOperationsType.Generic;
			if (!ULS.GetOverrideTraceLevel(ref ulsTraceLevel))
			{
				ulsTraceLevel = ULSTraceLevel.Unexpected;
			}
		}
	}

	internal delegate bool RunEventReceiver(object receiver, SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData);

	internal delegate bool RunRemoteEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties);

	private sealed class EventFiringContext : IDisposable
	{
		private bool m_allowEventFiring;

		internal bool AllowEventFiring => m_allowEventFiring;

		internal EventFiringContext(bool allowEventFiring)
		{
			m_allowEventFiring = allowEventFiring;
		}

		private EventFiringContext()
		{
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (m_allowEventFiring)
			{
				if (!disposing)
				{
					ULS.SendTraceTag(2428954u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Monitorable, "A valid EventFiringContext instance is being finalized. Find which code path does not disposed of it.");
				}
				DepthOfExecutingEventReceivers--;
				if (CallContext.GetData(CALL_CONTEXT_EVENT_DEPTH_KEY) is SPEventReceiverDepth sPEventReceiverDepth)
				{
					CallContext.SetData(CALL_CONTEXT_EVENT_DEPTH_KEY, --sPEventReceiverDepth.Depth);
				}
				m_allowEventFiring = false;
			}
		}

		~EventFiringContext()
		{
			Dispose(disposing: false);
		}
	}

	private const int m_maxDepthOfExecutingEventReceivers = 10;

	private const int MAX_DEPTH_USERCODE_EVENTRECEIVERS = 6;

	private const int m_maxCheckForPostEvents = 10;

	private const int m_maxWaitForPostEventsPerCheck = 20;

	private const int m_eventReceiverObjectSize = 16;

	private static Guid EncodeErrorMessageKillswitch = new Guid("E835A720-6EC5-4921-B96B-BA82A5BB6FCA");

	private static int s_runningLocalEventReceiversCount = 0;

	private static int s_runningRemoteEventReceiversCount = 0;

	private static string s_fileSystemObjectTypePropertyName = "FileSystemObjectType";

	private static LocalDataStoreSlot m_tlsEventFiringDisabled;

	private static LocalDataStoreSlot m_tlsEventExceptionTrackingEnabled;

	private static LocalDataStoreSlot m_tlsDepthOfExecutingEventReceivers;

	private static string CALL_CONTEXT_EVENT_DEPTH_KEY = "userCodeEventDepth";

	private static int m_postEventCount;

	private static ManualResetEvent m_queueTrackEvent = new ManualResetEvent(initialState: true);

	internal static bool EventFiringDisabled
	{
		get
		{
			EnsureTlsEventFiringDisabled();
			object data = Thread.GetData(m_tlsEventFiringDisabled);
			return data != null && (bool)data;
		}
		set
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2364365u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Set EventFiringDisabled to [{0}].  Stack trace: [{1}]", value, Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1));
			}
			else
			{
				ULS.SendTraceTag(5563351u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Set EventFiringDisabled to [{0}].", value);
			}
			EventFiringDisabledNoTrace = value;
		}
	}

	private static bool EventFiringDisabledNoTrace
	{
		set
		{
			try
			{
				EnsureTlsEventFiringDisabled();
				Thread.SetData(m_tlsEventFiringDisabled, value);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(2130437u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Unexpected, "Thread.SetData throws InvalidOperationException: " + ex.Message);
			}
		}
	}

	internal static bool EventExceptionTrackingEnabled
	{
		get
		{
			EnsureTlsEventExceptionTrackingEnabled();
			object data = Thread.GetData(m_tlsEventExceptionTrackingEnabled);
			return data != null && (bool)data;
		}
		set
		{
			ULS.SendTraceTag(2417375u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Set EventExceptionTrackingEnabled to [{0}].  Stack trace: [{1}]", value, Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1));
			EnsureTlsEventExceptionTrackingEnabled();
			Thread.SetData(m_tlsEventExceptionTrackingEnabled, value);
		}
	}

	internal static int DepthOfExecutingEventReceivers
	{
		get
		{
			EnsureTlsDepthOfExecutingEventReceivers();
			object data = Thread.GetData(m_tlsDepthOfExecutingEventReceivers);
			return (data != null) ? ((int)data) : 0;
		}
		set
		{
			EnsureTlsDepthOfExecutingEventReceivers();
			Thread.SetData(m_tlsDepthOfExecutingEventReceivers, value);
		}
	}

	internal static int EventReceiverObjectSize => 16;

	internal static int RunningLocalEventReceiversCount => s_runningLocalEventReceiversCount;

	internal static int RunningRemoteEventReceiversCount => s_runningRemoteEventReceiversCount;

	internal static string FileSystemObjectTypePropertyName => s_fileSystemObjectTypePropertyName;

	public void DeleteSite(Guid siteId)
	{
		SPSite sPSite = new SPSite(siteId);
		sPSite.Delete(deleteADAccounts: false, gradualDelete: true);
		sPSite.Dispose();
	}

	public void FixEventReceiversForNewList(bool fAdminOperation, ref byte[] userToken, string webFullUrl, Guid listId)
	{
		SPUserToken userToken2 = new SPUserToken(userToken);
		SPSecurity.RunAsUser(userToken2, delegate
		{
			using SPSite sPSite = new SPSite(webFullUrl);
			if (fAdminOperation)
			{
				sPSite.AdministratorOperationMode = true;
			}
			SPListCollection lists = sPSite.OpenWeb().Lists;
			lists.FixEventReceivers(listId);
		});
	}

	public void ExecuteItemEventReceivers(ref byte[] userToken, ref Guid tranLockerId, ref object receivers, ref ItemEventReceiverParams itemEventParams, out object changedFields, out EventReceiverResult eventResult, out string errorMessage)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1878145u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Calling ExecuteItemEventReceivers() for list {0} on item {1}", itemEventParams.guidListId, itemEventParams.iListItemId);
		changedFields = null;
		eventResult = (EventReceiverResult)0;
		errorMessage = null;
		using EventFiringContext eventFiringContext = GetEventFiringContext();
		if (eventFiringContext.AllowEventFiring)
		{
			using (SPItemEventProperties sPItemEventProperties = new SPItemEventProperties(userToken, itemEventParams, marshalOnDemand: true))
			{
				InvokeEventReceivers<SPItemEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, userToken, tranLockerId, RunItemEventReceiverHelper, RunRemoteItemEventReceiverHelper, receivers, sPItemEventProperties, checkCancel: true, SPEventReceiverOperationsType.Generic);
				CheckEventReceiverStatus(sPItemEventProperties, out eventResult, out errorMessage);
				changedFields = ((sPItemEventProperties.Status == SPEventReceiverStatus.Continue) ? sPItemEventProperties.ArrayOfChangedProperties() : null);
				return;
			}
		}
	}

	public void EnqueueItemEventReceivers(ref byte[] userToken, ref object receivers, ref ItemEventReceiverParams itemEventParams)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		using EventFiringContext eventFiringContext = GetEventFiringContext();
		if (eventFiringContext.AllowEventFiring)
		{
			try
			{
				SPItemEventProperties properties = new SPItemEventProperties(userToken, itemEventParams, marshalOnDemand: false);
				EnqueueItemEventReceivers(ref userToken, ref receivers, properties, SPEventReceiverOperationsType.Generic);
				return;
			}
			catch (Exception ex)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "EnqueueItemEventReceivers exception: {0}).", new object[1] { ex.Message });
				ULS.SendTraceTag(1599302u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
				return;
			}
		}
	}

	private void EnqueueItemEventReceivers(ref byte[] userToken, ref object receivers, SPItemEventProperties properties, SPEventReceiverOperationsType operationsType)
	{
		bool flag = false;
		EventCallbackData<SPItemEventProperties> eventCallbackData = new EventCallbackData<SPItemEventProperties>(userToken, RunItemEventReceiverHelper, RunRemoteItemEventReceiverHelper, receivers, properties);
		try
		{
			switch (operationsType)
			{
			case SPEventReceiverOperationsType.Generic:
				flag = SPThreadPool.QueueUserWorkItemWithImpersonation(HandleEventCallback<SPItemEventReceiver, SPItemEventProperties>, eventCallbackData);
				break;
			case SPEventReceiverOperationsType.ServiceAppRequest:
				eventCallbackData.OperationsType = SPEventReceiverOperationsType.ServiceAppRequest;
				flag = SPThreadPool.QueueUserWorkItemWithCurrentContext(HandleEventCallback<SPItemEventReceiver, SPItemEventProperties>, eventCallbackData, new SPUserToken(userToken));
				break;
			}
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "EnqueueItemEventReceivers exception: {0}).", new object[1] { ex.Message });
			ULS.SendTraceTag(1593504u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
		}
		if (flag)
		{
			AddPostQueueTrack();
		}
	}

	internal void EnqueueItemEventReceivers(byte[] userToken, SPEventReceiverDefinition[] receivers, SPItemEventProperties itemEventProps, SPEventReceiverOperationsType operationsType)
	{
		if (receivers == null)
		{
			throw new ArgumentNullException("receivers");
		}
		object[,] array = new object[16, receivers.Length];
		for (int i = 0; i < receivers.Length; i++)
		{
			SPEventReceiverDefinition sPEventReceiverDefinition = receivers[i];
			array[0, i] = sPEventReceiverDefinition.UrlWithAppIdentifier;
			array[1, i] = sPEventReceiverDefinition.Assembly;
			array[2, i] = sPEventReceiverDefinition.Class;
			array[3, i] = sPEventReceiverDefinition.SolutionId.ToByteArray();
			array[4, i] = sPEventReceiverDefinition.Data;
			array[5, i] = sPEventReceiverDefinition.SolutionHash;
			array[6, i] = sPEventReceiverDefinition.SolutionValidatorsHash;
			array[7, i] = sPEventReceiverDefinition.SolutionValidationErrorUrl;
			array[8, i] = sPEventReceiverDefinition.SolutionValidationErrorMessage;
			array[9, i] = sPEventReceiverDefinition.Id.ToByteArray();
			array[10, i] = sPEventReceiverDefinition.ContextType.ToByteArray();
			array[11, i] = sPEventReceiverDefinition.ContextEventType.ToByteArray();
			array[12, i] = sPEventReceiverDefinition.ContextId.ToByteArray();
			array[13, i] = sPEventReceiverDefinition.ContextObjectId.ToByteArray();
			array[14, i] = sPEventReceiverDefinition.ContextCollectionId.ToByteArray();
			array[15, i] = sPEventReceiverDefinition.UrlUse;
		}
		object receivers2 = array;
		EnqueueItemEventReceivers(ref userToken, ref receivers2, itemEventProps, operationsType);
	}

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
		using (EventFiringContext eventFiringContext = GetEventFiringContext())
		{
			if (eventFiringContext.AllowEventFiring)
			{
				EventCallbackData<SPEntityInstanceEventProperties> state = new EventCallbackData<SPEntityInstanceEventProperties>(userToken.BinaryToken, null, RunRemoteEntityInstanceEventReceiver, array, entityEventProps);
				try
				{
					flag = SPThreadPool.QueueUserWorkItemWithCurrentContext(HandleEventCallback<SPEntityInstanceEventReceiver, SPEntityInstanceEventProperties>, state, userToken);
				}
				catch (Exception ex)
				{
					string output = string.Format(CultureInfo.InvariantCulture, "EnqueueEntityInstanceEventReceivers exception: {0}).", new object[1] { ex.Message });
					ULS.SendTraceTag(1942616u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
				}
			}
		}
		if (flag)
		{
			AddPostQueueTrack();
		}
	}

	internal static bool RunEmailEventReceiverHelper(object receiver, SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
	{
		SPEmailEventProperties sPEmailEventProperties = (SPEmailEventProperties)properties;
		sPEmailEventProperties.EmailMessage.MessageStream.Seek(0L, SeekOrigin.Begin);
		(receiver as SPEmailEventReceiver).EmailReceived(sPEmailEventProperties.List, sPEmailEventProperties.EmailMessage, receiverData);
		return false;
	}

	internal static bool RunItemEventReceiverDirect(string assembly, string classname, Guid solutionId, SPItemEventProperties properties, SPEventContext context, string receiverData, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage)
	{
		SPItemEventReceiver receiver = null;
		SPUserCodeInfo userCodeInfo = new SPUserCodeInfo(assembly, classname, solutionId, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, Guid.Empty);
		if (solutionId == Guid.Empty)
		{
			receiver = LoadEventReceiver<SPItemEventReceiver>(assembly, classname, out var _);
		}
		RunItemEventReceiver(receiver, userCodeInfo, properties, context, receiverData);
		return properties.Status != SPEventReceiverStatus.Continue;
	}

	private static void RunEventReceiverOutProc(SPUserCodeInfo userCodeInfo, SPEventPropertiesBase properties)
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
		ULS.SendTraceTag(2375684u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Run out-proc event receiver: Event type = [{0}], Solution ID = [{1}], Event receiver assembly = [{2}], Event receiver class = [{3}]", properties.EventType, context.SolutionId, (context.AssemblyName == null) ? "<null>" : context.AssemblyName, (context.TypeName == null) ? "<null>" : context.TypeName);
		EventResults result = new EventResults(SPEventReceiverStatus.CancelWithError);
		SecurityContext.RunAsProcess(delegate
		{
			object obj = null;
			using (SPSite site = new SPSite(siteId))
			{
				try
				{
					obj = SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeEventHandlerWrapper), site, context);
				}
				catch (Exception ex)
				{
					if (!SPManager.PeekIsUpgradeRunning())
					{
						throw;
					}
					SPUserCodeTracing.SendTraceTag(3224978u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Microsoft.SharePoint.Upgrade.SPManager.PeekIsUpgradeRunning()=true. Ignoring exception: {0}", ex.ToString());
					result.Status = SPEventReceiverStatus.Continue;
				}
			}
			if (obj != null)
			{
				result = SPUserCodeExecutionManager.Deserialize<EventResults>((byte[])obj);
			}
		});
		ULS.SendTraceTag(2375685u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Returned from out-proc event receiver: Status = [{0}], ErrorMessage = [{1}], RedirectUrl = [{2}]", result.Status, (result.ErrorMessage == null) ? "<null>" : result.ErrorMessage, (result.RedirectUrl == null) ? "<null>" : result.RedirectUrl);
		properties.Status = result.Status;
		properties.ErrorMessage = result.ErrorMessage;
		properties.RedirectUrl = result.RedirectUrl;
		if (properties is SPItemEventProperties sPItemEventProperties && result.ChangedProperties != null && result.ChangedProperties.Count > 0)
		{
			IDictionaryEnumerator enumerator = result.ChangedProperties.GetEnumerator();
			while (enumerator.MoveNext())
			{
				sPItemEventProperties.AfterProperties[(string)enumerator.Key] = enumerator.Value;
			}
		}
	}

	internal static void ParseUrlAppIdentifier(SPWeb web, string url, out string receiverUrl, out string receiverAppIdentifier)
	{
		ParseUrlAppIdentifier(url, out receiverUrl, out receiverAppIdentifier);
		if (receiverUrl != null && receiverUrl.StartsWith("~remoteAppUrl", StringComparison.Ordinal) && web != null && web.IsAppWeb && web.RemoteAppUrl != null)
		{
			string text = receiverUrl;
			receiverUrl = web.RemoteAppUrl.AbsoluteUri.TrimEnd('/') + receiverUrl.Substring("~remoteAppUrl".Length);
			string output = string.Format(CultureInfo.InvariantCulture, "The receiver url {0} has been changed to {1}.", new object[2] { text, receiverUrl });
			ULS.SendTraceTag(1120226u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
		}
	}

	internal static void ParseUrlAppIdentifier(string url, out string receiverUrl, out string receiverAppIdentifier)
	{
		SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue(url);
		receiverUrl = sPFieldUrlValue.Url;
		receiverAppIdentifier = ((sPFieldUrlValue.Url == sPFieldUrlValue.Description || string.IsNullOrEmpty(sPFieldUrlValue.Description)) ? null : sPFieldUrlValue.Description);
	}

	private static SPRemoteEventResult CallRemoteEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPWeb web, Guid siteId, SPUserToken userToken, string url, SPRemoteEventProperties properties)
	{
		ParseUrlAppIdentifier(web, url, out var receiverUrl, out var receiverAppIdentifier);
		return CallRemoteEventReceiver(remoteCallType, siteId, userToken, receiverUrl, receiverAppIdentifier, properties);
	}

	private static SPRemoteEventResult CallRemoteEventReceiver(SPRemoteEventReceiverCallType remoteCallType, Guid siteId, SPUserToken userToken, string receiverUrl, string receiverAppIdentifier, SPRemoteEventProperties properties)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "Calling the remote event receiver url {0} with app identifier {1}. Event type = [{2}]", new object[3]
		{
			receiverUrl,
			string.IsNullOrEmpty(receiverAppIdentifier) ? "<null>" : receiverAppIdentifier,
			Enum.GetName(typeof(SPRemoteEventType), properties.EventType)
		});
		ULS.SendTraceTag(4568993u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, output);
		string name = string.Format(CultureInfo.InvariantCulture, "Remote Event Receiver [{2}][{0}][{1}]", new object[3] { receiverUrl, receiverAppIdentifier, properties.EventType });
		IDisposable disposable = null;
		disposable = ((!SPEventPropertiesBase.IsEventTypeForItem(properties.EventType)) ? SPMonitoredScopeFactory.Create(4568995u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, name, (SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags)3, new SPSqlQueryCounter(3), new SPRequestUsageCounter(3), new SPServiceCallCounter(3), new SPMemoryCounter(0L), new SPCPUCycleCounter(0L), new SPDistributedCacheCounter(3), new SPExecutionTimeCounter(500u)) : SPMonitoredScopeFactory.Create(4568994u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, name, (SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags)3, new SPClaimsCounter(), new SPSqlQueryCounter(0), new SPRequestUsageCounter(0), new SPServiceCallCounter(0), new SPMemoryCounter(0L), new SPCPUCycleCounter(0L), new SPDistributedCacheCounter(0), new SPExecutionTimeCounter(100u)));
		SPRemoteEventResult sPRemoteEventResult;
		using (disposable)
		{
			sPRemoteEventResult = MakeRemoteEventReceiverCall(remoteCallType, siteId, userToken, receiverUrl, receiverAppIdentifier, properties);
		}
		if (sPRemoteEventResult == null)
		{
			sPRemoteEventResult = new SPRemoteEventResult();
			sPRemoteEventResult.Status = SPRemoteEventServiceStatus.Continue;
			if (remoteCallType == SPRemoteEventReceiverCallType.TwoWay)
			{
				string output2 = string.Format(CultureInfo.InvariantCulture, "Calling the remote event receiver url {0} with app id {1} returned a null result.", new object[2]
				{
					receiverUrl,
					string.IsNullOrEmpty(receiverAppIdentifier) ? "<null>" : receiverAppIdentifier
				});
				ULS.SendTraceTag(595554u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, output2);
			}
		}
		return sPRemoteEventResult;
	}

	private static SPRemoteEventResult MakeRemoteEventReceiverCall(SPRemoteEventReceiverCallType remoteCallType, Guid siteId, SPUserToken userToken, string receiverUrl, string receiverAppIdentifier, SPRemoteEventProperties properties)
	{
		SPRemoteEventResult result = null;
		EndpointAddress remoteAddress = new EndpointAddress(receiverUrl);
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
		using (RemoteEventServiceClient remoteEventServiceClient = new RemoteEventServiceClient(basicHttpBinding, remoteAddress))
		{
			using (new OperationContextScope(remoteEventServiceClient.InnerChannel))
			{
				SetContextTokenInProperties(properties, siteId, userToken, receiverUrl, receiverAppIdentifier);
				SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-ContextToken", properties.ContextToken);
				SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-CorrelationId", properties.CorrelationId.ToString());
				SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-ErrorCode", properties.ErrorCode);
				if (!SPKillSwitch.IsActivated(EncodeErrorMessageKillswitch, "6/2/2017", "MakeRemoteEventReceiverCall_EncodeErrorMessage"))
				{
					try
					{
						SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-ErrorMessage", properties.ErrorMessage);
					}
					catch (ArgumentException)
					{
						SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-ErrorMessage", string.Empty);
					}
					byte[] bytes = Encoding.UTF8.GetBytes(properties.ErrorMessage);
					string propertyValue = HttpServerUtility.UrlTokenEncode(bytes);
					SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-EncodedErrorMessage", propertyValue);
				}
				else
				{
					SetHttpHeaderMessageProperty(OperationContext.Current, "X-SP-ErrorMessage", properties.ErrorMessage);
				}
				SetTcpKeepAlive(uri, enabled: true, 15000, 20000);
				try
				{
					switch (remoteCallType)
					{
					case SPRemoteEventReceiverCallType.TwoWay:
						result = remoteEventServiceClient.ProcessEvent(properties);
						break;
					case SPRemoteEventReceiverCallType.OneWay:
						remoteEventServiceClient.ProcessOneWayEvent(properties);
						break;
					default:
						ULS.SendTraceTag(1434566u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Unexpected, "Remote receiver call type SPRemoteEventReceiverCallType.Skip is not expected.");
						break;
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(2408544u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Calling remote event receiver failed. URL = [{0}], App Identifier = [{1}], Event Type = [{2}], Exception = [{3}] ", receiverUrl, string.IsNullOrEmpty(receiverAppIdentifier) ? "<null>" : receiverAppIdentifier, properties.EventType, ex3.Message);
					SaveEventExecutionException(ex3);
					throw;
				}
			}
		}
		return result;
	}

	private static void SetContextTokenInProperties(SPRemoteEventProperties properties, Guid siteId, SPUserToken userToken, string receiverUrl, string receiverAppIdentifier)
	{
		if (!(siteId != Guid.Empty) || string.IsNullOrEmpty(receiverAppIdentifier) || userToken == null)
		{
			return;
		}
		string contextToken = "";
		using (SPSite site = new SPSite(siteId, userToken))
		{
			try
			{
				if (SPSecurity.SPAppAllowRunAsSystemAccountScope.AllowRunAsSystemAccount && userToken.IsSystemAccount && SPAppLifecycleEventCalloutTask.IsAppLifecycleEvent(properties.EventType))
				{
					ULS.SendTraceTag(4063261u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "User is system account and the event is a lifecycle event. Calling SPSecurityContext.GetSecurityTokenInElevatedMode()");
					string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(receiverAppIdentifier);
					contextToken = SPServerToAppServerAccessTokenManager.GetSecurityTokenInElevatedMode(clientIdFromAppPrincipalEncodedClaim, new Uri(receiverUrl), SPApplicationContextAccessTokenType.RemoteEventReceiverAppToken);
				}
				else
				{
					ULS.SendTraceTag(4063262u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Valid user is present. Calling SPServerToAppServerAccessTokenManager.GetAccessToken() from the user context");
					contextToken = SPServerToAppServerAccessTokenManager.GetAccessToken(SPServiceContext.GetContext(site), receiverAppIdentifier, new Uri(receiverUrl), SPApplicationContextAccessTokenType.RemoteEventReceiverAppToken, userToken);
				}
			}
			catch (Exception e)
			{
				string genericErrorText = SPResource.GetString(CultureInfo.CurrentUICulture, "GetContextTokenFailed", receiverUrl);
				properties.ErrorCode = SPRemoteEventReceiverErrorCode.GetContextTokenError.ToString();
				properties.ErrorMessage = Microsoft.SharePoint.Utilities.SPUtility.GetErrorMessageFromException(e, renderForEdit: false, genericErrorText, out var _);
			}
		}
		properties.ContextToken = contextToken;
		ULS.SendTraceTag(2359306u, ULSCat.msoulscat_WSS_DevEvents, string.IsNullOrEmpty(properties.ErrorCode) ? ULSTraceLevel.Verbose : ULSTraceLevel.High, "ContextToken = [{0}], ErrorCode = [{1}], ErrorMessage = [{2}]", properties.ContextToken, properties.ErrorCode, properties.ErrorMessage);
	}

	private static void SetHttpHeaderMessageProperty(OperationContext operationContext, string propertyName, string propertyValue)
	{
		HttpRequestMessageProperty httpRequestMessageProperty = null;
		if (operationContext.OutgoingMessageProperties.TryGetValue(HttpRequestMessageProperty.Name, out var value))
		{
			httpRequestMessageProperty = value as HttpRequestMessageProperty;
		}
		if (httpRequestMessageProperty == null)
		{
			httpRequestMessageProperty = new HttpRequestMessageProperty();
		}
		httpRequestMessageProperty.Headers.Add(propertyName, propertyValue);
		operationContext.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = httpRequestMessageProperty;
	}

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
				ULS.SendTraceTag(19722260u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Unexpected, "ServicePointManager.FindServicePoint returned null, so there is no ServicePoint to set a TCP keepalive");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(19722261u, ULSCat.msoulscat_WSS_DevEvents, ex, "Caught Exception attempting to set the TCP keepalive on the connection.");
		}
	}

	private static bool RunItemEventReceiverHelper(object receiver, SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
	{
		SPItemEventReceiver sPItemEventReceiver = (SPItemEventReceiver)receiver;
		SPItemEventProperties sPItemEventProperties = (SPItemEventProperties)properties;
		bool hasClosedWeb = sPItemEventProperties.HasClosedWeb;
		ULS.SendTraceTag(2188433u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event type = [{0}], Solution ID = [{1}], Event receiver assembly = [{2}], Event receiver class = [{3}], Site subscription ID = [{4}]", sPItemEventProperties.EventType, userCodeInfo.solutionId, (sPItemEventReceiver == null) ? "<null>" : sPItemEventReceiver.GetType().Assembly.FullName, (sPItemEventReceiver == null) ? "<null>" : sPItemEventReceiver.GetType().FullName, (sPItemEventProperties.Site == null || sPItemEventProperties.Site.SiteSubscription == null) ? Guid.Empty : sPItemEventProperties.Site.SiteSubscription.Id.Id);
		RunItemEventReceiver(sPItemEventReceiver, userCodeInfo, sPItemEventProperties, context, receiverData);
		if (!hasClosedWeb && sPItemEventProperties.HasClosedWeb)
		{
			ULS.SendTraceTag(1958921u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "An open web was closed in event receiver {0}.", sPItemEventReceiver.GetType().FullName);
		}
		return sPItemEventProperties.Status != SPEventReceiverStatus.Continue;
	}

	private static void RunItemEventReceiver(SPItemEventReceiver receiver, SPUserCodeInfo userCodeInfo, SPItemEventProperties properties, SPEventContext context, string receiverData)
	{
		properties.SetReceiverData(receiverData);
		properties.SetReceiverContext(context);
		if (receiver != null)
		{
			SPEventUtility.RunItemEventReceiverInProc(receiver, properties);
		}
		else if (userCodeInfo.solutionId != Guid.Empty && !properties.IsRestrictedList)
		{
			RunEventReceiverOutProc(userCodeInfo, properties);
		}
		ULS.SendTraceTag(7168353u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event receiver returned status {0}.", properties.Status);
	}

	private static bool RunRemoteItemEventReceiverHelper(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties)
	{
		SPItemEventProperties sPItemEventProperties = (SPItemEventProperties)properties;
		ULS.SendTraceTag(2188434u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event type = [{0}], Remote event service = [{1}], Site subscription ID = [{2}]", sPItemEventProperties.EventType, receiverUrl, (sPItemEventProperties.Site == null || sPItemEventProperties.Site.SiteSubscription == null) ? Guid.Empty : sPItemEventProperties.Site.SiteSubscription.Id.Id);
		RunRemoteItemEventReceiver(remoteCallType, userToken, receiverUrl, sPItemEventProperties);
		return sPItemEventProperties.Status != SPEventReceiverStatus.Continue;
	}

	private static void RunRemoteItemEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, SPItemEventProperties properties)
	{
		SPRemoteEventProperties sPRemoteEventProperties = new SPRemoteEventProperties();
		SPRemoteItemEventProperties sPRemoteItemEventProperties = new SPRemoteItemEventProperties();
		sPRemoteItemEventProperties.WebUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.WebPath);
		sPRemoteItemEventProperties.ListId = properties.ListId;
		sPRemoteItemEventProperties.ListTitle = properties.ListTitle;
		sPRemoteItemEventProperties.ListItemId = properties.ListItemId;
		sPRemoteItemEventProperties.Versionless = properties.Versionless;
		sPRemoteItemEventProperties.UserDisplayName = properties.UserDisplayName;
		sPRemoteItemEventProperties.UserLoginName = properties.UserLoginName;
		sPRemoteItemEventProperties.IsBackgroundSave = properties.IsBackgroundSave;
		sPRemoteItemEventProperties.CurrentUserId = properties.CurrentUserId;
		sPRemoteItemEventProperties.BeforeUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.BeforePath);
		sPRemoteItemEventProperties.AfterUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.AfterPath);
		ReadOnlyCollection<byte> externalNotificationMessage = properties.ExternalNotificationMessage;
		if (externalNotificationMessage != null && externalNotificationMessage.Count > 0)
		{
			sPRemoteItemEventProperties.ExternalNotificationMessage = externalNotificationMessage.ToArray();
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (DictionaryEntry beforeProperty in properties.BeforeProperties)
		{
			dictionary.Add((string)beforeProperty.Key, beforeProperty.Value);
		}
		sPRemoteItemEventProperties.BeforeProperties = dictionary;
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		foreach (DictionaryEntry afterProperty in properties.AfterProperties)
		{
			dictionary2.Add((string)afterProperty.Key, afterProperty.Value);
		}
		sPRemoteItemEventProperties.AfterProperties = dictionary2;
		sPRemoteEventProperties.EventType = (SPRemoteEventType)properties.EventType;
		sPRemoteEventProperties.ItemEventProperties = sPRemoteItemEventProperties;
		SPRemoteEventResult sPRemoteEventResult = CallRemoteEventReceiver(remoteCallType, properties.Web, properties.SiteId, userToken, receiverUrl, sPRemoteEventProperties);
		properties.Status = (SPEventReceiverStatus)sPRemoteEventResult.Status;
		properties.ErrorMessage = sPRemoteEventResult.ErrorMessage;
		properties.RedirectUrl = sPRemoteEventResult.RedirectUrl;
		if (properties.Status != SPEventReceiverStatus.Continue || sPRemoteEventResult.ChangedItemProperties == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> changedItemProperty in sPRemoteEventResult.ChangedItemProperties)
		{
			properties.AfterProperties[changedItemProperty.Key] = changedItemProperty.Value;
		}
	}

	private static bool RunRemoteEntityInstanceEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties)
	{
		SPEntityInstanceEventProperties sPEntityInstanceEventProperties = (SPEntityInstanceEventProperties)properties;
		SPRemoteEntityInstanceEventProperties sPRemoteEntityInstanceEventProperties = new SPRemoteEntityInstanceEventProperties();
		sPRemoteEntityInstanceEventProperties.EntityName = sPEntityInstanceEventProperties.EntityName;
		sPRemoteEntityInstanceEventProperties.EntityNamespace = sPEntityInstanceEventProperties.EntityNamespace;
		sPRemoteEntityInstanceEventProperties.LobSystemInstanceName = sPEntityInstanceEventProperties.LobSystemInstanceName;
		sPRemoteEntityInstanceEventProperties.NotificationContext = sPEntityInstanceEventProperties.NotificationContext;
		sPRemoteEntityInstanceEventProperties.NotificationMessage = sPEntityInstanceEventProperties.NotificationMessage.ToArray();
		SPRemoteEntityInstanceEventProperties entityInstanceEventProperties = sPRemoteEntityInstanceEventProperties;
		SPRemoteEventProperties sPRemoteEventProperties = new SPRemoteEventProperties();
		sPRemoteEventProperties.EventType = (SPRemoteEventType)sPEntityInstanceEventProperties.EventType;
		sPRemoteEventProperties.EntityInstanceEventProperties = entityInstanceEventProperties;
		SPRemoteEventResult sPRemoteEventResult = CallRemoteEventReceiver(remoteCallType, sPEntityInstanceEventProperties.Web, sPEntityInstanceEventProperties.SiteId, userToken, receiverUrl, sPRemoteEventProperties);
		sPEntityInstanceEventProperties.Status = (SPEventReceiverStatus)sPRemoteEventResult.Status;
		sPEntityInstanceEventProperties.ErrorMessage = sPRemoteEventResult.ErrorMessage;
		sPEntityInstanceEventProperties.RedirectUrl = sPRemoteEventResult.RedirectUrl;
		return sPEntityInstanceEventProperties.Status != SPEventReceiverStatus.Continue;
	}

	public void ExecuteListEventReceivers(ref byte[] userToken, ref Guid tranLockerId, ref object receivers, ref ListEventReceiverParams listEventParams, out EventReceiverResult eventResult, out string errorMessage)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		eventResult = (EventReceiverResult)0;
		errorMessage = null;
		using EventFiringContext eventFiringContext = GetEventFiringContext();
		if (eventFiringContext.AllowEventFiring)
		{
			using (SPListEventProperties properties = new SPListEventProperties(userToken, listEventParams, marshalOnDemand: true))
			{
				InvokeEventReceivers<SPListEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, userToken, tranLockerId, RunListEventReceiverHelper, RunRemoteListEventReceiverHelper, receivers, properties, checkCancel: true, SPEventReceiverOperationsType.Generic);
				CheckEventReceiverStatus(properties, out eventResult, out errorMessage);
				return;
			}
		}
	}

	public void EnqueueListEventReceivers(ref byte[] userToken, ref object receivers, ref ListEventReceiverParams listEventParams)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		using EventFiringContext eventFiringContext = GetEventFiringContext();
		if (eventFiringContext.AllowEventFiring)
		{
			try
			{
				SPListEventProperties listEventProperties = new SPListEventProperties(userToken, listEventParams, marshalOnDemand: false);
				EnqueueListEventReceivers(ref userToken, ref receivers, listEventProperties);
				return;
			}
			catch (Exception ex)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "EnqueueListEventReceivers exception: {0}).", new object[1] { ex.Message });
				ULS.SendTraceTag(1599303u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
				return;
			}
		}
	}

	private void EnqueueListEventReceivers(ref byte[] userToken, ref object receivers, SPListEventProperties listEventProperties)
	{
		bool flag = false;
		EventCallbackData<SPListEventProperties> state = new EventCallbackData<SPListEventProperties>(userToken, RunListEventReceiverHelper, RunRemoteListEventReceiverHelper, receivers, listEventProperties);
		try
		{
			flag = SPThreadPool.QueueUserWorkItemWithImpersonation(HandleEventCallback<SPListEventReceiver, SPListEventProperties>, state);
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "EnqueueListEventReceivers exception: {0}).", new object[1] { ex.Message });
			ULS.SendTraceTag(1593506u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
		}
		if (flag)
		{
			AddPostQueueTrack();
		}
	}

	private static bool RunListEventReceiverHelper(object receiver, SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
	{
		SPListEventReceiver sPListEventReceiver = (SPListEventReceiver)receiver;
		SPListEventProperties sPListEventProperties = (SPListEventProperties)properties;
		ULS.SendTraceTag(2188435u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Solution ID = [{1}], Event receiver assembly = [{2}], Event receiver class = [{3}]", sPListEventProperties.EventType, userCodeInfo.solutionId, (sPListEventReceiver == null) ? "<null>" : sPListEventReceiver.GetType().Assembly.FullName, (sPListEventReceiver == null) ? "<null>" : sPListEventReceiver.GetType().FullName);
		RunListEventReceiver(sPListEventReceiver, userCodeInfo, sPListEventProperties, receiverData);
		return sPListEventProperties.Status != SPEventReceiverStatus.Continue;
	}

	private static void RunListEventReceiver(SPListEventReceiver receiver, SPUserCodeInfo userCodeInfo, SPListEventProperties properties, string receiverData)
	{
		properties.SetReceiverData(receiverData);
		if (receiver != null)
		{
			SPEventUtility.RunListEventReceiverInProc(receiver, properties);
		}
		else if (userCodeInfo.solutionId != Guid.Empty)
		{
			RunEventReceiverOutProc(userCodeInfo, properties);
		}
	}

	private static bool RunRemoteListEventReceiverHelper(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties)
	{
		SPListEventProperties sPListEventProperties = (SPListEventProperties)properties;
		ULS.SendTraceTag(2188436u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Remote event service = [{1}]", sPListEventProperties.EventType, receiverUrl);
		RunRemoteListEventReceiver(remoteCallType, userToken, receiverUrl, sPListEventProperties);
		return sPListEventProperties.Status != SPEventReceiverStatus.Continue;
	}

	private static void RunRemoteListEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, SPListEventProperties properties)
	{
		SPRemoteEventProperties sPRemoteEventProperties = new SPRemoteEventProperties();
		SPRemoteListEventProperties sPRemoteListEventProperties = new SPRemoteListEventProperties();
		sPRemoteListEventProperties.WebUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.WebPath);
		sPRemoteListEventProperties.ListId = properties.ListId;
		sPRemoteListEventProperties.ListTitle = properties.ListTitle;
		sPRemoteListEventProperties.FieldName = properties.FieldName;
		sPRemoteListEventProperties.FieldXml = properties.FieldXml;
		sPRemoteListEventProperties.TemplateId = properties.TemplateId;
		sPRemoteListEventProperties.FeatureId = properties.FeatureId;
		sPRemoteEventProperties.EventType = (SPRemoteEventType)properties.EventType;
		sPRemoteEventProperties.ListEventProperties = sPRemoteListEventProperties;
		SPRemoteEventResult sPRemoteEventResult = CallRemoteEventReceiver(remoteCallType, properties.Web, properties.SiteId, userToken, receiverUrl, sPRemoteEventProperties);
		properties.Status = (SPEventReceiverStatus)sPRemoteEventResult.Status;
		properties.ErrorMessage = sPRemoteEventResult.ErrorMessage;
		properties.RedirectUrl = sPRemoteEventResult.RedirectUrl;
	}

	internal static SPEventReceiverStatus RunRemoteAppLifecycleEventReceiver(Guid siteId, SPUserToken userToken, string receiverUrl, string appIdentifier, SPRemoteEventType eventType, Uri hostWebFullUrl, Uri appWebFullUrl, SPAppLifecycleRemoteEventProperties lifecycleProperties)
	{
		SPRemoteAppEventProperties appEventProperties = new SPRemoteAppEventProperties(hostWebFullUrl, appWebFullUrl, lifecycleProperties.Version, lifecycleProperties.PreviousVersion, lifecycleProperties.ProductId, lifecycleProperties.AssetId, lifecycleProperties.ContentMarket);
		SPRemoteEventProperties sPRemoteEventProperties = new SPRemoteEventProperties();
		sPRemoteEventProperties.EventType = eventType;
		sPRemoteEventProperties.AppEventProperties = appEventProperties;
		SPRemoteEventResult sPRemoteEventResult = CallRemoteEventReceiver(SPRemoteEventReceiverCallType.TwoWay, siteId, userToken, receiverUrl, appIdentifier, sPRemoteEventProperties);
		return (SPEventReceiverStatus)sPRemoteEventResult.Status;
	}

	private static bool RunWebEventReceiverHelper(object receiver, SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
	{
		SPWebEventReceiver sPWebEventReceiver = (SPWebEventReceiver)receiver;
		SPWebEventProperties sPWebEventProperties = (SPWebEventProperties)properties;
		ULS.SendTraceTag(2188437u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Solution ID = [{1}], Event receiver assembly = [{2}], Event receiver class = [{3}]", sPWebEventProperties.EventType, userCodeInfo.solutionId, (sPWebEventReceiver == null) ? "<null>" : sPWebEventReceiver.GetType().Assembly.FullName, (sPWebEventReceiver == null) ? "<null>" : sPWebEventReceiver.GetType().FullName);
		RunWebEventReceiver(sPWebEventReceiver, userCodeInfo, sPWebEventProperties, receiverData);
		return sPWebEventProperties.Status != SPEventReceiverStatus.Continue;
	}

	private static void RunWebEventReceiver(SPWebEventReceiver receiver, SPUserCodeInfo userCodeInfo, SPWebEventProperties properties, string receiverData)
	{
		properties.SetReceiverData(receiverData);
		if (receiver != null)
		{
			SPEventUtility.RunWebEventReceiverInProc(receiver, properties);
		}
		else if (userCodeInfo.solutionId != Guid.Empty)
		{
			RunEventReceiverOutProc(userCodeInfo, properties);
		}
	}

	private static bool RunRemoteWebEventReceiverHelper(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties)
	{
		SPWebEventProperties sPWebEventProperties = (SPWebEventProperties)properties;
		ULS.SendTraceTag(2188438u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Remote event service = [{1}]", sPWebEventProperties.EventType, receiverUrl);
		RunRemoteWebEventReceiver(remoteCallType, userToken, receiverUrl, sPWebEventProperties);
		return sPWebEventProperties.Status != SPEventReceiverStatus.Continue;
	}

	private static void RunRemoteWebEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, SPWebEventProperties properties)
	{
		SPRemoteEventProperties sPRemoteEventProperties = new SPRemoteEventProperties();
		SPRemoteWebEventProperties sPRemoteWebEventProperties = new SPRemoteWebEventProperties();
		sPRemoteWebEventProperties.FullUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.FullPath);
		sPRemoteWebEventProperties.ServerRelativeUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.ServerRelativePath);
		sPRemoteWebEventProperties.NewServerRelativeUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.NewServerRelativePath);
		sPRemoteEventProperties.EventType = (SPRemoteEventType)properties.EventType;
		sPRemoteEventProperties.WebEventProperties = sPRemoteWebEventProperties;
		SPRemoteEventResult sPRemoteEventResult = CallRemoteEventReceiver(remoteCallType, properties.Web, properties.SiteId, userToken, receiverUrl, sPRemoteEventProperties);
		properties.Status = (SPEventReceiverStatus)sPRemoteEventResult.Status;
		properties.ErrorMessage = sPRemoteEventResult.ErrorMessage;
		properties.RedirectUrl = sPRemoteEventResult.RedirectUrl;
	}

	public void ExecuteWebEventReceivers(ref byte[] userToken, ref Guid tranLockerId, ref object receivers, ref WebEventReceiverParams webEventParams, out EventReceiverResult eventResult, out string errorMessage)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		eventResult = (EventReceiverResult)0;
		errorMessage = null;
		using EventFiringContext eventFiringContext = GetEventFiringContext();
		if (eventFiringContext.AllowEventFiring)
		{
			using (SPWebEventProperties properties = new SPWebEventProperties(userToken, webEventParams, marshalOnDemand: true))
			{
				InvokeEventReceivers<SPWebEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, userToken, tranLockerId, RunWebEventReceiverHelper, RunRemoteWebEventReceiverHelper, receivers, properties, checkCancel: true, SPEventReceiverOperationsType.Generic);
				CheckEventReceiverStatus(properties, out eventResult, out errorMessage);
				return;
			}
		}
	}

	public void EnqueueWebEventReceivers(ref byte[] userToken, ref object receivers, ref WebEventReceiverParams webEventParams)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		using EventFiringContext eventFiringContext = GetEventFiringContext();
		if (eventFiringContext.AllowEventFiring)
		{
			try
			{
				SPWebEventProperties webEventProperties = new SPWebEventProperties(userToken, webEventParams, marshalOnDemand: false);
				EnqueueWebEventReceivers(ref userToken, ref receivers, webEventProperties);
				return;
			}
			catch (Exception ex)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "EnqueueWebEventReceivers exception: {0}).", new object[1] { ex.Message });
				ULS.SendTraceTag(1599304u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
				return;
			}
		}
	}

	private void EnqueueWebEventReceivers(ref byte[] userToken, ref object receivers, SPWebEventProperties webEventProperties)
	{
		bool flag = false;
		EventCallbackData<SPWebEventProperties> state = new EventCallbackData<SPWebEventProperties>(userToken, RunWebEventReceiverHelper, RunRemoteWebEventReceiverHelper, receivers, webEventProperties);
		try
		{
			flag = SPThreadPool.QueueUserWorkItemWithImpersonation(HandleEventCallback<SPWebEventReceiver, SPWebEventProperties>, state);
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "EnqueueWebEventReceivers exception: {0}).", new object[1] { ex.Message });
			ULS.SendTraceTag(1593536u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
		}
		if (flag)
		{
			AddPostQueueTrack();
		}
	}

	private static bool RunSecurityEventReceiverHelper(object receiver, SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
	{
		SPSecurityEventReceiver sPSecurityEventReceiver = receiver as SPSecurityEventReceiver;
		SPSecurityEventProperties sPSecurityEventProperties = properties as SPSecurityEventProperties;
		ULS.SendTraceTag(2188439u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Solution ID = [{1}], Event receiver assembly = [{2}], Event receiver class = [{3}]", sPSecurityEventProperties.EventType, userCodeInfo.solutionId, (sPSecurityEventReceiver == null) ? "<null>" : sPSecurityEventReceiver.GetType().Assembly.FullName, (sPSecurityEventReceiver == null) ? "<null>" : sPSecurityEventReceiver.GetType().FullName);
		RunSecurityEventReceiver(sPSecurityEventReceiver, userCodeInfo, sPSecurityEventProperties, receiverData);
		return sPSecurityEventProperties.Status != SPEventReceiverStatus.Continue;
	}

	private static void RunSecurityEventReceiver(SPSecurityEventReceiver receiver, SPUserCodeInfo userCodeInfo, SPSecurityEventProperties properties, string receiverData)
	{
		properties.SetReceiverData(receiverData);
		if (receiver != null)
		{
			SPEventUtility.RunSecurityEventReceiverInProc(receiver, properties);
		}
		else if (userCodeInfo.solutionId != Guid.Empty)
		{
			RunEventReceiverOutProc(userCodeInfo, properties);
		}
	}

	private static bool RunRemoteSecurityEventReceiverHelper(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, object properties)
	{
		SPSecurityEventProperties sPSecurityEventProperties = (SPSecurityEventProperties)properties;
		ULS.SendTraceTag(2188440u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Event type = [{0}], Remote event service = [{1}]", sPSecurityEventProperties.EventType, receiverUrl);
		RunRemoteSecurityEventReceiver(remoteCallType, userToken, receiverUrl, sPSecurityEventProperties);
		return sPSecurityEventProperties.Status != SPEventReceiverStatus.Continue;
	}

	private static void RunRemoteSecurityEventReceiver(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, string receiverUrl, SPSecurityEventProperties properties)
	{
		SPRemoteEventProperties sPRemoteEventProperties = new SPRemoteEventProperties();
		SPRemoteSecurityEventProperties securityEventProperties = new SPRemoteSecurityEventProperties(properties);
		sPRemoteEventProperties.EventType = (SPRemoteEventType)properties.EventType;
		sPRemoteEventProperties.SecurityEventProperties = securityEventProperties;
		SPRemoteEventResult sPRemoteEventResult = CallRemoteEventReceiver(remoteCallType, properties.Web, properties.SiteId, userToken, receiverUrl, sPRemoteEventProperties);
		properties.Status = (SPEventReceiverStatus)sPRemoteEventResult.Status;
		properties.ErrorMessage = sPRemoteEventResult.ErrorMessage;
		properties.RedirectUrl = sPRemoteEventResult.RedirectUrl;
	}

	public void ExecuteSecurityEventReceivers(ref byte[] userToken, ref Guid tranLockerId, ref object receivers, ref SecurityEventReceiverParams securityEventParams, out EventReceiverResult eventResult, out string errorMessage)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		eventResult = (EventReceiverResult)0;
		errorMessage = null;
		using EventFiringContext eventFiringContext = GetEventFiringContext();
		if (eventFiringContext.AllowEventFiring)
		{
			using (SPSecurityEventProperties properties = new SPSecurityEventProperties(securityEventParams, marshalOnDemand: true))
			{
				InvokeEventReceivers<SPSecurityEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, userToken, tranLockerId, RunSecurityEventReceiverHelper, RunRemoteSecurityEventReceiverHelper, receivers, properties, checkCancel: true, SPEventReceiverOperationsType.Generic);
				CheckEventReceiverStatus(properties, out eventResult, out errorMessage);
				return;
			}
		}
	}

	public void EnqueueSecurityEventReceivers(ref byte[] userToken, ref object receivers, ref SecurityEventReceiverParams securityEventParams)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		using EventFiringContext eventFiringContext = GetEventFiringContext();
		if (eventFiringContext.AllowEventFiring)
		{
			try
			{
				SPSecurityEventProperties securityEventProperties = new SPSecurityEventProperties(securityEventParams, marshalOnDemand: false);
				EnqueueSecurityEventReceivers(ref userToken, ref receivers, securityEventProperties);
				return;
			}
			catch (Exception ex)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "EnqueueSecurityEventReceivers exception: {0}).", new object[1] { ex.Message });
				ULS.SendTraceTag(1599305u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
				return;
			}
		}
	}

	private void EnqueueSecurityEventReceivers(ref byte[] userToken, ref object receivers, SPSecurityEventProperties securityEventProperties)
	{
		bool flag = false;
		EventCallbackData<SPSecurityEventProperties> state = new EventCallbackData<SPSecurityEventProperties>(userToken, RunSecurityEventReceiverHelper, RunRemoteSecurityEventReceiverHelper, receivers, securityEventProperties);
		try
		{
			flag = SPThreadPool.QueueUserWorkItemWithImpersonation(HandleEventCallback<SPSecurityEventReceiver, SPSecurityEventProperties>, state);
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "EnqueueSecurityEventReceivers exception: {0}).", new object[1] { ex.Message });
			ULS.SendTraceTag(1593538u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, output);
		}
		if (flag)
		{
			AddPostQueueTrack();
		}
	}

	internal static void ExecuteWorkflowEventReceivers(ref byte[] userToken, Guid tranLockerId, object receivers, SPWorkflowEventProperties properties)
	{
		using EventFiringContext eventFiringContext = GetEventFiringContext();
		if (eventFiringContext.AllowEventFiring)
		{
			RunEventReceiver runEventReceiver = SPWorkflowEventManager.RunWorkflowEventReceiverHelper;
			InvokeEventReceivers<SPWorkflowEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, userToken, tranLockerId, runEventReceiver, null, receivers, properties, checkCancel: true, SPEventReceiverOperationsType.Generic);
		}
	}

	internal static void EnqueueWorkflowEventReceivers(ref byte[] userToken, object receivers, SPWorkflowEventProperties properties)
	{
		using EventFiringContext eventFiringContext = GetEventFiringContext();
		if (eventFiringContext.AllowEventFiring)
		{
			RunEventReceiver runEventReceiverParam = SPWorkflowEventManager.RunWorkflowEventReceiverHelper;
			EventCallbackData<SPWorkflowEventProperties> state = new EventCallbackData<SPWorkflowEventProperties>(userToken, runEventReceiverParam, null, receivers, properties);
			if (SPThreadPool.QueueUserWorkItemWithImpersonation(HandleEventCallback<SPWorkflowEventReceiver, SPWorkflowEventProperties>, state))
			{
				AddPostQueueTrack();
			}
		}
	}

	private void CheckEventReceiverStatus(SPEventPropertiesBase properties, out EventReceiverResult eventResult, out string errorMessage)
	{
		switch (properties.Status)
		{
		case SPEventReceiverStatus.Continue:
			eventResult = (EventReceiverResult)0;
			errorMessage = null;
			break;
		case SPEventReceiverStatus.CancelNoError:
			eventResult = (EventReceiverResult)1;
			errorMessage = null;
			break;
		case SPEventReceiverStatus.CancelWithError:
			CancelWithError(properties, out eventResult, out errorMessage);
			break;
		case SPEventReceiverStatus.CancelWithRedirectUrl:
			if (IsBeforeEvent(properties.EventType))
			{
				CancelWithError(properties, out eventResult, out errorMessage);
				RedirectRequest(properties.RedirectUrl);
			}
			else
			{
				eventResult = (EventReceiverResult)0;
				errorMessage = null;
			}
			break;
		default:
			eventResult = (EventReceiverResult)0;
			errorMessage = null;
			break;
		}
	}

	private void CancelWithError(SPEventPropertiesBase properties, out EventReceiverResult eventResult, out string errorMessage)
	{
		eventResult = (EventReceiverResult)2;
		errorMessage = properties.ErrorMessage;
		if (errorMessage == null)
		{
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverCancelRequest");
		}
	}

	private void RedirectRequest(string url)
	{
		HttpContext current = HttpContext.Current;
		if (current != null && !string.IsNullOrEmpty(url))
		{
			Microsoft.SharePoint.Utilities.SPUtility.Redirect(url, SPRedirectFlags.Default, current);
		}
	}

	private static bool IsBeforeEvent(SPEventReceiverType eventType)
	{
		if (eventType >= SPEventReceiverType.ItemAdded)
		{
			return false;
		}
		return true;
	}

	private static void HandleEventCallback<ReceiverType, PropertiesType>(object callbackData)
	{
		int depthOfExecutingEventReceivers = DepthOfExecutingEventReceivers;
		IDisposable disposable = null;
		try
		{
			EventCallbackData<PropertiesType> eventCallbackData = (EventCallbackData<PropertiesType>)callbackData;
			disposable = eventCallbackData.properties as IDisposable;
			EventFiringDisabled = eventCallbackData.eventFiringDisabled;
			DepthOfExecutingEventReceivers = eventCallbackData.depthOfExecutingEventReceivers;
			Thread.CurrentThread.CurrentCulture = eventCallbackData.culture;
			Thread.CurrentThread.CurrentUICulture = eventCallbackData.uiCulture;
			using (new SPAsyncThreadDiagnosticsContext(eventCallbackData.correlationId, eventCallbackData.ulsTraceLevel, eventCallbackData.isDeveloperDashboardEnabled))
			{
				InvokeEventReceivers<ReceiverType>(SPRemoteEventReceiverCallType.OneWay, eventCallbackData.userToken, Guid.Empty, eventCallbackData.runEventReceiver, eventCallbackData.runRemoteEventReceiver, eventCallbackData.receivers, eventCallbackData.properties, checkCancel: false, eventCallbackData.OperationsType);
			}
		}
		finally
		{
			RemovePostQueueTrack();
			DepthOfExecutingEventReceivers = depthOfExecutingEventReceivers;
			if (disposable != null)
			{
				try
				{
					disposable.Dispose();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1684484722u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
				}
			}
			if (HttpContext.Current == null)
			{
				SPRequestManager.ForceDisposal();
			}
		}
	}

	private static void GetWebListId(object properties, out SPWeb web, out Guid listId)
	{
		web = null;
		listId = Guid.Empty;
		if (properties is SPItemEventProperties sPItemEventProperties)
		{
			web = sPItemEventProperties.Web;
			listId = sPItemEventProperties.ListId;
		}
		else if (properties is SPListEventProperties sPListEventProperties)
		{
			web = sPListEventProperties.Web;
			listId = sPListEventProperties.ListId;
		}
		else if (properties is SPWebEventProperties sPWebEventProperties)
		{
			web = sPWebEventProperties.Web;
		}
		else if (properties is SPSecurityEventProperties sPSecurityEventProperties)
		{
			web = sPSecurityEventProperties.Web;
		}
		else if (properties is SPEntityInstanceEventProperties sPEntityInstanceEventProperties)
		{
			web = sPEntityInstanceEventProperties.Web;
		}
	}

	private static void GetAppPermissions(SPWeb web, Guid listId, Dictionary<string, bool> appPermissions)
	{
		using (new SPMonitoredScope("SPEventManager.GetAppPermissions"))
		{
			SPAppPrincipalPermissionsManager.DoesAppHaveContentPermission(web, listId, SPAppPrincipalPermissionKind.Manage, appPermissions);
		}
	}

	private static Dictionary<string, bool> GetRemoteEventReceiverAppPermissions(object[,] eventReceivers, object properties)
	{
		Dictionary<string, bool> dictionary = null;
		int upperBound = eventReceivers.GetUpperBound(1);
		for (int i = 0; i <= upperBound; i++)
		{
			string text = (string)eventReceivers[0, i];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			ParseUrlAppIdentifier(text, out var _, out var receiverAppIdentifier);
			if (receiverAppIdentifier != null)
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, bool>();
				}
				dictionary[receiverAppIdentifier] = false;
			}
		}
		if (dictionary != null)
		{
			GetWebListId(properties, out var web, out var listId);
			GetAppPermissions(web, listId, dictionary);
		}
		return dictionary;
	}

	private static bool CallingRemoteEventReceiverIsAllowed(string url, Dictionary<string, bool> remoteEventReceiverAppPermissions)
	{
		bool result = false;
		ParseUrlAppIdentifier(url, out var _, out var receiverAppIdentifier);
		if (receiverAppIdentifier == null)
		{
			result = true;
		}
		else if (remoteEventReceiverAppPermissions != null)
		{
			result = remoteEventReceiverAppPermissions[receiverAppIdentifier];
		}
		return result;
	}

	internal static void InvokeEventReceivers<ReceiverType>(SPRemoteEventReceiverCallType remoteCallType, byte[] userTokenBytes, Guid tranLockerId, RunEventReceiver runEventReceiver, RunRemoteEventReceiver runRemoteEventReceiver, object receivers, object properties, bool checkCancel, SPEventReceiverOperationsType operationsType)
	{
		SPUserToken userToken = new SPUserToken(userTokenBytes);
		InvokeEventReceivers<ReceiverType>(remoteCallType, userToken, tranLockerId, runEventReceiver, runRemoteEventReceiver, receivers, properties, checkCancel, operationsType);
	}

	internal static void InvokeEventReceivers<ReceiverType>(SPRemoteEventReceiverCallType remoteCallType, SPUserToken userToken, Guid tranLockerId, RunEventReceiver runEventReceiver, RunRemoteEventReceiver runRemoteEventReceiver, object receivers, object properties, bool checkCancel, SPEventReceiverOperationsType operationsType)
	{
		Microsoft.SharePoint.Utilities.SPUtility.SetCurrentThreadLockerId(tranLockerId);
		object[,] array = (object[,])receivers;
		int upperBound = array.GetUpperBound(1);
		bool canceled = false;
		Dictionary<string, bool> remoteEventReceiverAppPermissions = GetRemoteEventReceiverAppPermissions(array, properties);
		for (int i = 0; i <= upperBound; i++)
		{
			string error = null;
			bool eventFiringDisabled = EventFiringDisabled;
			string text = (string)array[0, i];
			string text2 = (string)array[1, i];
			string text3 = (string)array[2, i];
			SPEventReceiverUrlUse sPEventReceiverUrlUse = (SPEventReceiverUrlUse)array[15, i];
			Guid guid = ((array[9, i] is byte[] b) ? new Guid(b) : Guid.Empty);
			ULS.SendTraceTag(4569024u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Invoking EventReceiver - [Id: {0}]", guid.ToString());
			try
			{
				if (string.IsNullOrEmpty(text) || sPEventReceiverUrlUse == SPEventReceiverUrlUse.DataOnly)
				{
					SPEventPropertiesBase sPEventPropertiesBase = properties as SPEventPropertiesBase;
					SPEventReceiverType sPEventReceiverType = sPEventPropertiesBase?.EventType ?? SPEventReceiverType.InvalidReceiver;
					if (sPEventPropertiesBase != null)
					{
						sPEventPropertiesBase.Url = text;
					}
					string name = string.Format(CultureInfo.InvariantCulture, "Event Receiver [{2}][{0}][{1}]", new object[3] { text2, text3, sPEventReceiverType });
					bool isReceiverWorkflow = text2.Equals("Microsoft.SharePoint.WorkflowServices, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c") && text3.Equals("Microsoft.SharePoint.WorkflowServices.ContentSubscriptionEventReceiver");
					IDisposable disposable = null;
					disposable = ((!SPEventPropertiesBase.IsEventTypeForItem(sPEventReceiverType)) ? SPMonitoredScopeFactory.Create(4569026u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, name, (SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags)3, new SPSqlQueryCounter(3), new SPRequestUsageCounter(3), new SPServiceCallCounter(3), new SPMemoryCounter(0L), new SPCPUCycleCounter(0L), new SPDistributedCacheCounter(3), new SPExecutionTimeCounter(500u)) : SPMonitoredScopeFactory.Create(4569025u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, name, (SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags)3, new SPClaimsCounter(), new SPSqlQueryCounter(0), new SPRequestUsageCounter(0), new SPServiceCallCounter(0), new SPMemoryCounter(0L), new SPCPUCycleCounter(0L), new SPDistributedCacheCounter(0), new SPExecutionTimeCounter(100u)));
					using (disposable)
					{
						try
						{
							Interlocked.Increment(ref s_runningLocalEventReceiversCount);
							InvokeEventReceiver<ReceiverType>(userToken, tranLockerId, runEventReceiver, receivers, i, properties, operationsType, isReceiverWorkflow, out canceled, out error);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(7168354u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Event receiver threw an exception: {0}.", ex.ToString());
							SaveEventExecutionException(ex);
							throw;
						}
						finally
						{
							Interlocked.Decrement(ref s_runningLocalEventReceiversCount);
						}
					}
				}
				else if (remoteCallType != SPRemoteEventReceiverCallType.Skip)
				{
					if (CallingRemoteEventReceiverIsAllowed(text, remoteEventReceiverAppPermissions))
					{
						try
						{
							Interlocked.Increment(ref s_runningRemoteEventReceiversCount);
							canceled = runRemoteEventReceiver(remoteCallType, userToken, text, properties);
						}
						finally
						{
							Interlocked.Decrement(ref s_runningRemoteEventReceiversCount);
						}
					}
					else
					{
						ULS.SendTraceTag(2744410u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Calling '{0}' is not allowed because its app does not have the permission.", text);
					}
				}
				if (checkCancel && canceled)
				{
					break;
				}
			}
			catch (SPUserCodeValidationFailedException ex2)
			{
				ULS.SendTraceTag(4995097u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "SPUserCodeValidationFailedException: Code='{0}', Message='{1}', Url='{2}'.", ex2.ErrorCode, ex2.ValidationErrorMessage, ex2.ValidationErrorUrl);
				HttpContext current = HttpContext.Current;
				if (current != null && !string.IsNullOrEmpty(ex2.ValidationErrorUrl))
				{
					Microsoft.SharePoint.Utilities.SPUtility.Redirect(ex2.ValidationErrorUrl, SPRedirectFlags.Default, current);
					continue;
				}
				SPEventPropertiesBase sPEventPropertiesBase2 = (SPEventPropertiesBase)properties;
				sPEventPropertiesBase2.Status = SPEventReceiverStatus.CancelWithError;
				sPEventPropertiesBase2.ErrorMessage = ex2.ValidationErrorMessage;
			}
			catch (Exception innerException)
			{
				string text4;
				if (string.IsNullOrEmpty(text))
				{
					while (innerException.InnerException != null)
					{
						innerException = innerException.InnerException;
					}
					text4 = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverFailedWithException", text3, text2);
				}
				else
				{
					text4 = SPResource.GetString(CultureInfo.CurrentUICulture, "RemoteEventReceiverFailedWithException", text);
				}
				ULS.SendTraceTag(595555u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, text4 + " " + innerException.Message);
				SPEventPropertiesBase sPEventPropertiesBase3 = (SPEventPropertiesBase)properties;
				sPEventPropertiesBase3.ErrorMessage = innerException.Message;
			}
			finally
			{
				EventFiringDisabledNoTrace = eventFiringDisabled;
			}
		}
	}

	internal static void InvokeEventReceiver<ReceiverType>(SPUserToken userToken, Guid tranLockerId, RunEventReceiver runEventReceiver, object receivers, int n, object properties, SPEventReceiverOperationsType operationsType, bool isReceiverWorkflow, out bool canceled, out string error)
	{
		canceled = false;
		error = null;
		object[,] array = (object[,])receivers;
		string assembly = (string)array[1, n];
		string classname = (string)array[2, n];
		Guid guid = ((array[3, n] == null) ? Guid.Empty : new Guid((byte[])array[3, n]));
		string data = (string)array[4, n];
		string solutionHash = (string)array[5, n];
		string solutionValidatorsHash = (string)array[6, n];
		string solutionValidationErrorUrl = (string)array[7, n];
		string solutionValidationErrorMessage = (string)array[8, n];
		SPEventContext context = new SPEventContext((byte[])array[9, n], (byte[])array[10, n], (byte[])array[11, n], (byte[])array[12, n], (byte[])array[13, n], (byte[])array[14, n]);
		ReceiverType receiver = default(ReceiverType);
		SPUserCodeInfo userCodeInfo = default(SPUserCodeInfo);
		ref SPUserCodeInfo reference = ref userCodeInfo;
		reference = new SPUserCodeInfo(assembly, classname, guid, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, tranLockerId);
		if (guid == Guid.Empty)
		{
			receiver = LoadEventReceiver<ReceiverType>(assembly, classname, out error);
			if (receiver == null)
			{
				return;
			}
		}
		if (userToken == null || operationsType == SPEventReceiverOperationsType.ServiceAppRequest)
		{
			canceled = runEventReceiver(receiver, userCodeInfo, properties, context, data);
			return;
		}
		bool cancelResult = false;
		SPSecurity.RunAsUser(userToken, delegate
		{
			try
			{
				cancelResult = runEventReceiver(receiver, userCodeInfo, properties, context, data);
			}
			finally
			{
				if (properties != null && properties is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}, isReceiverWorkflow);
		canceled = cancelResult;
	}

	private static void SaveEventExecutionException(Exception ex)
	{
		if (EventExceptionTrackingEnabled)
		{
			SPEventExecutionScopeData current = SPEventExecutionScopeData.Current;
			current.EventExecutionExceptions.Add(ex);
		}
	}

	private static ReceiverType LoadEventReceiver<ReceiverType>(string assembly, string classname, out string error)
	{
		ReceiverType result = default(ReceiverType);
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
				Type type = receiverAssembly.GetType(classname, throwOnError: true, ignoreCase: false);
				result = (ReceiverType)Activator.CreateInstance(type);
			}
		}
		catch (Exception ex)
		{
			error = ex.Message;
			result = default(ReceiverType);
		}
		if (!string.IsNullOrEmpty(error))
		{
			ULSEvent.eventWSSEventManagerError.Send(error);
		}
		return result;
	}

	private static bool ValidEventReceiver<ReceiverType>(string assembly, string classname, out string error)
	{
		ReceiverType val = LoadEventReceiver<ReceiverType>(assembly, classname, out error);
		return val != null;
	}

	internal static bool ValidAssemblyForEvent(SPEventReceiverType type, string assembly, string classname, out string error)
	{
		error = "";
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
			return ValidEventReceiver<SPItemEventReceiver>(assembly, classname, out error);
		case SPEventReceiverType.FieldAdding:
		case SPEventReceiverType.FieldUpdating:
		case SPEventReceiverType.FieldDeleting:
		case SPEventReceiverType.ListAdding:
		case SPEventReceiverType.ListDeleting:
		case SPEventReceiverType.FieldAdded:
		case SPEventReceiverType.FieldUpdated:
		case SPEventReceiverType.FieldDeleted:
		case SPEventReceiverType.ListAdded:
		case SPEventReceiverType.ListDeleted:
			return ValidEventReceiver<SPListEventReceiver>(assembly, classname, out error);
		case SPEventReceiverType.SiteDeleting:
		case SPEventReceiverType.WebDeleting:
		case SPEventReceiverType.WebMoving:
		case SPEventReceiverType.WebAdding:
		case SPEventReceiverType.SiteMovingFromGeoLocation:
		case SPEventReceiverType.SiteDeleted:
		case SPEventReceiverType.WebDeleted:
		case SPEventReceiverType.WebMoved:
		case SPEventReceiverType.WebProvisioned:
		case SPEventReceiverType.WebRestored:
			return ValidEventReceiver<SPWebEventReceiver>(assembly, classname, out error);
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
			return ValidEventReceiver<SPSecurityEventReceiver>(assembly, classname, out error);
		case SPEventReceiverType.WorkflowStarting:
		case SPEventReceiverType.WorkflowStarted:
		case SPEventReceiverType.WorkflowPostponed:
		case SPEventReceiverType.WorkflowCompleted:
			return ValidEventReceiver<SPWorkflowEventReceiver>(assembly, classname, out error);
		case SPEventReceiverType.EmailReceived:
			return ValidEventReceiver<SPEmailEventReceiver>(assembly, classname, out error);
		case SPEventReceiverType.ContextEvent:
			return true;
		case SPEventReceiverType.EntityInstanceAdded:
		case SPEventReceiverType.EntityInstanceUpdated:
		case SPEventReceiverType.EntityInstanceDeleted:
			return ValidEventReceiver<SPEntityInstanceEventReceiver>(assembly, classname, out error);
		default:
			return false;
		}
	}

	internal static void WaitForPostEvents()
	{
		if (!SPSecurity.CurrentProcessIsWebServer() && SPUserCodeContext.Current.Role != SPUserCodeContextRole.WorkerProcessProxy)
		{
			int num = 0;
			while (0 < m_postEventCount && num < 10)
			{
				Thread.Sleep(20);
				num++;
			}
		}
	}

	public static bool WaitForPostEvents(TimeSpan timeOut)
	{
		return m_queueTrackEvent.WaitOne(timeOut, exitContext: false);
	}

	private static void EnsureDataSlot(ref LocalDataStoreSlot dataSlot)
	{
		if (dataSlot != null)
		{
			return;
		}
		using (SPInitializeOnceLock.AcquireWriterLock())
		{
			if (dataSlot == null)
			{
				dataSlot = Thread.AllocateDataSlot();
			}
		}
	}

	private static void EnsureTlsEventFiringDisabled()
	{
		EnsureDataSlot(ref m_tlsEventFiringDisabled);
	}

	private static void EnsureTlsEventExceptionTrackingEnabled()
	{
		EnsureDataSlot(ref m_tlsEventExceptionTrackingEnabled);
	}

	private static void EnsureTlsDepthOfExecutingEventReceivers()
	{
		EnsureDataSlot(ref m_tlsDepthOfExecutingEventReceivers);
	}

	private static bool AllowEventFiringFromWorkerProcessProxy()
	{
		bool result;
		if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessProxy)
		{
			SPEventReceiverDepth sPEventReceiverDepth = CallContext.GetData(CALL_CONTEXT_EVENT_DEPTH_KEY) as SPEventReceiverDepth;
			if (sPEventReceiverDepth == null)
			{
				sPEventReceiverDepth = new SPEventReceiverDepth();
				CallContext.SetData(CALL_CONTEXT_EVENT_DEPTH_KEY, sPEventReceiverDepth);
			}
			if (6 > sPEventReceiverDepth.Depth)
			{
				result = true;
				sPEventReceiverDepth.Depth++;
			}
			else
			{
				result = false;
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	private static EventFiringContext GetEventFiringContext()
	{
		bool flag = true;
		bool flag2;
		if (EventFiringDisabled)
		{
			flag2 = false;
		}
		else
		{
			int depthOfExecutingEventReceivers = DepthOfExecutingEventReceivers;
			if (10 > depthOfExecutingEventReceivers)
			{
				flag = AllowEventFiringFromWorkerProcessProxy();
				flag2 = flag;
				if (flag2)
				{
					DepthOfExecutingEventReceivers = depthOfExecutingEventReceivers + 1;
				}
			}
			else
			{
				flag2 = false;
			}
		}
		ULS.SendTraceTag(2364366u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "allowEventFiring = [{0}], EventFiringDisabled = [{1}], DepthOfExecutingEventReceivers = [{2}], allowEventFiringFromWorkerProcessProxy = [{3}]", flag2, EventFiringDisabled, DepthOfExecutingEventReceivers, flag);
		return new EventFiringContext(flag2);
	}

	internal static void AddPostQueueTrack()
	{
		if (1 == Interlocked.Increment(ref m_postEventCount))
		{
			m_queueTrackEvent.Reset();
		}
	}

	internal static void RemovePostQueueTrack()
	{
		if (Interlocked.Decrement(ref m_postEventCount) == 0)
		{
			m_queueTrackEvent.Set();
		}
	}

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
}
