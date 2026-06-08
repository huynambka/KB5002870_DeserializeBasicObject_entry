using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Text;
using System.Threading;
using BihConsumerInterop;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.CoreServices.Transport;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Services.Diagnostics;
using Microsoft.Ceres.InteractionEngine.Component;
using Microsoft.Ceres.InteractionEngine.Services.UlsLogging;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Auth;
using Microsoft.Office.Server.Search.Query.Diagnostics;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.Office.Server.Search.Query.Ims.Http;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.Office.Server.Search.WebServices;
using Microsoft.Office.Server.Search.WebServices.Authentication;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.Office.Server.Search.Query.Ims;

public class ImsQueryInternalComponent : AbstractContainerManaged, IUlsLoggingService, IQueryHealthMonitoringService, IQueryConfigurationListener
{
	private sealed class ComponentStateChangeMutex
	{
	}

	private const int ServicePortDeltaFromBasePort = 4;

	private static string componentName = typeof(ImsQueryInternalComponent).FullName;

	private static readonly BihConsumerRetail bihConsumerObject = new BihConsumerRetail(string.Empty, "ImsQueryInternalComponent");

	private ServiceHost serviceHost;

	private ServiceHost serviceHostLocalMonitoring;

	private readonly AutoResetEvent stopping = new AutoResetEvent(initialState: false);

	private bool serviceHostStarted;

	private bool serviceHostLocalMonitoringStarted;

	private bool serviceHostHttpEndpointStarted;

	private bool hasServiceHostInStartingStage;

	private readonly ComponentStateChangeMutex componentStateChangeMutex = new ComponentStateChangeMutex();

	private INodeLocal nodeLocal;

	private string nodeName;

	private string constellation;

	private string serviceEndpoint;

	private bool serviceStarted;

	private static readonly Dictionary<int, ULSPerfmonInstance> CounterInstances = new Dictionary<int, ULSPerfmonInstance>();

	private Timer sharedServiceMonitorTimer;

	private Guid applicationId = Guid.Empty;

	private static bool _firstSharedServiceMonitorIteration = true;

	private static int _sharedServiceMonitorRotationIndex = 0;

	private static string _sharedServiceMonitorPortalUrl = null;

	private readonly ManualResetEvent routingConfigured = new ManualResetEvent(initialState: false);

	[Injected]
	public IFlowHandleRegistry FlowHandleRegistry { get; set; }

	[Exposed]
	public IQueryHealthMonitoringService QueryHealthMonitoringService => (IQueryHealthMonitoringService)(object)this;

	[Injected]
	public IQueryPipelineService QueryPipelineService { get; set; }

	[Exposed]
	public IUlsLoggingService UlsLoggingService => (IUlsLoggingService)(object)this;

	[Exposed(/*Could not decode attribute arguments.*/)]
	public IQueryConfigurationListener QueryConfiguruationListenener => (IQueryConfigurationListener)(object)this;

	[Injected]
	public INodeLocal NodeLocal
	{
		get
		{
			return nodeLocal;
		}
		set
		{
			nodeLocal = value;
			if (nodeLocal != null && nodeLocal.NodeProperties.TryGetValue("Managed.Node.SystemDisplayName", out var value2) && value2 != null && !Guid.TryParse(value2.ToString(), out applicationId))
			{
				applicationId = Guid.Empty;
			}
			GetNodeNameAndServiceEndpoint();
			GetConstellation();
		}
	}

	[Injected]
	public IQueryThrottlingService QueryThrottlingService { get; set; }

	[Injected(Filter = "(TransportType=Wcf)")]
	public IWcfTransportConfigurator TransportConfigurator { get; set; }

	public override void Activating()
	{
		ULS.SendTraceTag(2199750u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Activate {0}", new object[1] { ((object)this).GetType().Name });
		((AbstractContainerManaged)this).Activating();
		ThreadPool.QueueUserWorkItem(Setup, null);
	}

	public void RoutingServiceConfigured()
	{
		routingConfigured.Set();
	}

	private void SetupHttpQueryEndpoint(IImsService service, Guid ssaId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		OAuthTokenValidator.InitializeOAuthModuleSti(GetSettingsFilePath());
		string[] prefixes = new string[1] { "https://+:443/query/" };
		EvoAuthenticationHandler authTokenHandler = new EvoAuthenticationHandler(new DefaultEvoTokenValidIssuer("https://{0}.{1}.sponlinesearch.com"));
		RealmResolver realmResolver = new RealmResolver(ssaId);
		ImsHttpQueryHandler handler = new ImsHttpQueryHandler(service, ssaId, constellation, (IOAuthTokenValidator)new OAuthTokenValidator(), authTokenHandler, new ServiceContextScopeFactory(), new SpoSearchChallengeProvider(), new XapSearchChallengeProvider(), (IRealmResolver)(object)realmResolver, new FailoverRedirectionHandler(ssaId), new TenantRedirectionHandler(ssaId));
		GenericHttpServerWorker genericHttpServerWorker = new GenericHttpServerWorker("HttpQueryEndpoint", prefixes, (IHttpRequestHandler)(object)handler);
		((IThreadManager)((AbstractContainerManaged)this).Manager).StartWorker((IWorker)(object)genericHttpServerWorker);
	}

	private string GetSettingsFilePath()
	{
		string text = "IniFiles";
		object value = null;
		if (nodeLocal != null && nodeLocal.NodeProperties.TryGetValue("InstallRoot", out value) && value != null)
		{
			string text2 = Path.Combine(value.ToString(), text);
			if (Directory.Exists(text2))
			{
				return text2;
			}
		}
		ULS.SendTraceTag(24413152u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "{0}: No {1} available in {1}.", new object[3] { componentName, text, value });
		return "C:\\Program Files\\Microsoft Office Servers\\16.0\\Search\\Runtime\\1.0\\IniFiles";
	}

	private void Setup(object state)
	{
		SearchServiceApplication application = SearchServiceApplication.GetApplication(applicationId);
		bool flag = false;
		if ((SPPersistedObject)(object)application != (SPPersistedObject)null)
		{
			flag = application.ActiveTopologies != null && application.ActiveTopologies.Count() > 1;
		}
		if (flag)
		{
			routingConfigured.WaitOne();
		}
		FlowHandleRegistry.PerfCounter = PerformanceCounter.CreateInstance(nodeName, (Category)2);
		SetupServiceHost();
		StartSharedServiceMonitoring();
	}

	public override void Deactivating()
	{
		ULS.SendTraceTag(2199753u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Deactivate {0}", new object[1] { ((object)this).GetType().Name });
		CleanupComponent();
		((AbstractContainerManaged)this).Deactivating();
	}

	public override void Unresolving()
	{
		ULS.SendTraceTag(2199754u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Unresolve {0}", new object[1] { ((object)this).GetType().Name });
		CleanupComponent();
		((AbstractContainerManaged)this).Unresolving();
	}

	public override void Failing()
	{
		ULS.SendTraceTag(2199755u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Fail {0}", new object[1] { ((object)this).GetType().Name });
		CleanupComponent();
		((AbstractContainerManaged)this).Failing();
	}

	public override void ShuttingDown()
	{
		ULS.SendTraceTag(2199756u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Shut down {0}", new object[1] { ((object)this).GetType().Name });
		CleanupComponent();
		Events.SendQueryProcessingComponentStoppedEvent();
		((AbstractContainerManaged)this).ShuttingDown();
	}

	private void SetupServiceHost()
	{
		lock (componentStateChangeMutex)
		{
			if (hasServiceHostInStartingStage)
			{
				return;
			}
			hasServiceHostInStartingStage = true;
		}
		try
		{
			Guid guid = Guid.Empty;
			if (NodeLocal.NodeProperties.TryGetValue("Managed.Node.SystemDisplayName", out var value) && value is string g)
			{
				guid = new Guid(g);
			}
			if (Guid.Empty.Equals(guid))
			{
				ULS.SendTraceTag(4321420u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, "{0} : Search service application ID is not specified, queries routed directly from SSA proxy will fail");
			}
			ULS.SendTraceTag(2199757u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "{0} : Setup service host for {1} and SSA {2}", new object[3]
			{
				componentName,
				((object)this).GetType().Name,
				guid
			});
			ImsQueryInternal imsQueryInternal = new ImsQueryInternal(guid, constellation, nodeName, FlowHandleRegistry, QueryPipelineService, QueryThrottlingService, (Action<string, Exception>)base.ComponentRequestingFailed);
			bool flag = false;
			lock (componentStateChangeMutex)
			{
				flag = serviceHostStarted;
			}
			if (!flag)
			{
				serviceHost = TransportConfigurator.CreateServiceHost("ImsQueryInternal", (object)new ImsQueryInternalHandler((IImsService)(object)imsQueryInternal, ImsQueryInternalRequestConstants.WcfRequest), "ImsQueryInternal", typeof(IImsService));
				bihConsumerObject.BehaveAndThrow("ImsQueryInternalComponent::SetupServiceHost", new Exception[3]
				{
					new CommunicationException(),
					new OutOfMemoryException(),
					new Exception()
				});
				serviceHost.Open();
				lock (componentStateChangeMutex)
				{
					serviceHostStarted = true;
				}
			}
			bool flag2 = false;
			lock (componentStateChangeMutex)
			{
				flag2 = serviceHostLocalMonitoringStarted;
			}
			if (!flag2)
			{
				ImsQueryInternalHandler imsQueryInternalHandler = new ImsQueryInternalHandler((IImsService)(object)new ImsQueryInternalLocalMonitoring(imsQueryInternal), ImsQueryInternalRequestConstants.WcfRequest);
				serviceHostLocalMonitoring = TransportConfigurator.CreateServiceHost("ImsQueryInternalLocalMonitoring", (object)imsQueryInternalHandler, "ImsQueryInternalLocalMonitoring", typeof(IImsService));
				serviceHostLocalMonitoring.Open();
				bool flag3 = false;
				lock (componentStateChangeMutex)
				{
					serviceHostLocalMonitoringStarted = true;
					flag3 = serviceHostHttpEndpointStarted;
				}
				if (Flighting.IsFeatureEnabled("TWSSearchQueryEndpoint", TimeSpan.FromMinutes(5.0)) && !flag3)
				{
					SetupHttpQueryEndpoint((IImsService)(object)new ImsQueryInternalHandler((IImsService)(object)imsQueryInternal, ImsQueryInternalRequestConstants.HttpRequest), guid);
					lock (componentStateChangeMutex)
					{
						serviceHostHttpEndpointStarted = true;
					}
				}
			}
			SendServiceStartedEvent();
			Events.SendQueryProcessingComponentStartedEvent();
		}
		catch (CommunicationException e)
		{
			HandleExceptionAndFailComponent("Unable to initialize WCF service", e);
		}
		catch (OutOfMemoryException e2)
		{
			HandleExceptionAndFailComponent("Unable to start WCF service due to insufficient memory", e2);
		}
		catch (Exception e3)
		{
			HandleExceptionAndFailComponent("Unknown error when initializing WCF service", e3);
		}
		finally
		{
			lock (componentStateChangeMutex)
			{
				hasServiceHostInStartingStage = false;
			}
		}
	}

	private void StartSharedServiceMonitoring()
	{
		Timer timer = null;
		lock (componentStateChangeMutex)
		{
			if (sharedServiceMonitorTimer == null)
			{
				sharedServiceMonitorTimer = new Timer(SharedServiceMonitor, this, -1, -1);
			}
			timer = sharedServiceMonitorTimer;
		}
		timer.Change(0, -1);
	}

	private static ISecureStoreProvider CreateSecureStoreProvider()
	{
		ISecureStoreProvider val = null;
		bool flag = false;
		try
		{
			val = SecureStoreProviderFactory.Create();
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			flag = true;
			ULS.SendTraceTag(8447631u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Shared service health monitoring: Exception in SecureStoreProviderFactory.Create: " + ex3);
		}
		if (val == null && !flag)
		{
			ULS.SendTraceTag(8447632u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Shared service health monitoring: Can't get secure store provider from factory");
		}
		return val;
	}

	private static void GetRestrictedCredentials(ISecureStoreProvider secureStoreProvider)
	{
		try
		{
			TaskTimeout.GetRestrictedCredentialsTimeout(secureStoreProvider, "credential name for probing -- no result expected", 1000);
		}
		catch (SecureStoreServiceTargetApplicationNotFoundException)
		{
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(8447633u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Shared service health monitoring: Exception in GetRestrictedCredentials: " + ex4);
		}
	}

	private static SPSiteSubscriptionSettings GetSiteSubscribstionSettings(SPServiceContext serviceContext, SearchServiceApplication ssa)
	{
		SPSiteSubscriptionSettings val = null;
		try
		{
			val = SPSiteSubscriptionSettings.GetSettings(serviceContext);
			if (!Guid.Empty.Equals(ssa.SharedServiceMonitoringTenant) && val == null)
			{
				ULS.SendTraceTag(8447634u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Shared service health monitoring: Couldn't get site subscription settings");
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(8447635u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Shared service health monitoring: Exception in SPSiteSubscriptionSettings.GetSettings: " + Logs.ExceptionInfo(ex3));
		}
		return val;
	}

	private static void ExecuteCsomQuery(string portalUrl)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		try
		{
			ClientContext val = new ClientContext(portalUrl);
			ICredentials credentials = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				credentials = (ICredentials)SPOAuth2BearerCredentials.Create();
			});
			((ClientRuntimeContext)val).Credentials = credentials;
			val.FormDigestHandlingEnabled = false;
			((ClientRuntimeContext)val).ExecutingWebRequest += delegate(object sndr, WebRequestEventArgs request)
			{
				request.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Authorization, "Bearer");
				request.WebRequestExecutor.WebRequest.PreAuthenticate = true;
			};
			Web web = val.Web;
			_ = web.Features;
			((ClientRuntimeContext)val).ExecuteQuery();
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(9320593u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Shared service health monitoring: Exception in ClientContext.ExecuteQuery: " + Logs.ExceptionInfo(ex3));
		}
	}

	private static T MaxOrDefault<T>(IList<T> values, T defaultValue)
	{
		if (values != null && values.Any())
		{
			return values.Max();
		}
		return defaultValue;
	}

	private static void RunSharedServiceMonitorIteration(SearchServiceApplication ssa)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, new SPSiteSubscriptionIdentifier(ssa.SharedServiceMonitoringTenant));
		List<long> list = new List<long>();
		List<long> list2 = new List<long>();
		List<long> list3 = new List<long>();
		List<long> list4 = new List<long>();
		string[] array = ssa.SharedServiceMonitoringSpecification.Split(';');
		string text = array[_sharedServiceMonitorRotationIndex % array.Count()];
		_sharedServiceMonitorRotationIndex++;
		SPServiceContextScope val = new SPServiceContextScope(context);
		try
		{
			string[] array2 = text.Split(',');
			string sharedServiceMonitorPortalUrl = default(string);
			foreach (string text2 in array2)
			{
				long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
				if (text2.Equals("sec"))
				{
					ISecureStoreProvider val2 = CreateSecureStoreProvider();
					long elapsedMilliseconds2 = stopwatch.ElapsedMilliseconds;
					list.Add(elapsedMilliseconds2 - elapsedMilliseconds);
					if (val2 != null)
					{
						GetRestrictedCredentials(val2);
					}
					long elapsedMilliseconds3 = stopwatch.ElapsedMilliseconds;
					list2.Add(elapsedMilliseconds3 - elapsedMilliseconds2);
				}
				else if (text2.Equals("site"))
				{
					SPSiteSubscriptionSettings siteSubscribstionSettings = GetSiteSubscribstionSettings(context, ssa);
					if (siteSubscribstionSettings.TryGetAdminProperty("PortalUrl", ref sharedServiceMonitorPortalUrl))
					{
						_sharedServiceMonitorPortalUrl = sharedServiceMonitorPortalUrl;
					}
					else
					{
						ULS.SendTraceTag(9320594u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Shared service health monitoring: Not able to get portal url for CSOM endpoint.");
					}
					long elapsedMilliseconds4 = stopwatch.ElapsedMilliseconds;
					list3.Add(elapsedMilliseconds4 - elapsedMilliseconds);
				}
				else if (text2.Equals("csom"))
				{
					if (_sharedServiceMonitorPortalUrl == null)
					{
						ULS.SendTraceTag(9320595u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Shared service health monitoring: No portal url set for CSOM endpoint.");
					}
					else
					{
						ExecuteCsomQuery(_sharedServiceMonitorPortalUrl);
					}
					long elapsedMilliseconds5 = stopwatch.ElapsedMilliseconds;
					list4.Add(elapsedMilliseconds5 - elapsedMilliseconds);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		StringBuilder stringBuilder = new StringBuilder("Shared service health monitoring:");
		if (list.Count > 0)
		{
			stringBuilder.AppendFormat(" SecureStoreProviderFactory.Create: {0}", ToStringUtils.ConcatenateToString<long>((IEnumerable<long>)list));
		}
		if (list2.Count > 0)
		{
			stringBuilder.AppendFormat("  GetRestrictedCredentials: {0}", ToStringUtils.ConcatenateToString<long>((IEnumerable<long>)list2));
		}
		if (list3.Count > 0)
		{
			stringBuilder.AppendFormat("  SPSiteSubscriptionSettings.GetSettings: {0}", ToStringUtils.ConcatenateToString<long>((IEnumerable<long>)list3));
		}
		if (list4.Count > 0)
		{
			stringBuilder.AppendFormat("  ClientContext.ExecuteQuery: {0}", ToStringUtils.ConcatenateToString<long>((IEnumerable<long>)list4));
		}
		string output = stringBuilder.ToString();
		ULS.SendTraceTag(8447636u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, output);
		if ((MaxOrDefault(list, 0L) > 15000 || MaxOrDefault(list2, 0L) > 15000 || MaxOrDefault(list3, 0L) > 15000 || MaxOrDefault(list4, 0L) > 15000) && !_firstSharedServiceMonitorIteration)
		{
			ULS.SendTraceTag(8447637u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, output);
		}
		_firstSharedServiceMonitorIteration = false;
	}

	private static void SharedServiceMonitor(object component)
	{
		if (!(component is ImsQueryInternalComponent imsQueryInternalComponent))
		{
			return;
		}
		lock (imsQueryInternalComponent.componentStateChangeMutex)
		{
			if (imsQueryInternalComponent.sharedServiceMonitorTimer == null)
			{
				return;
			}
		}
		try
		{
			int num = 3600;
			SearchServiceApplication application = SearchServiceApplication.GetApplication(imsQueryInternalComponent.applicationId);
			if ((SPPersistedObject)(object)application != (SPPersistedObject)null)
			{
				if (application.SharedServiceMonitoringEnabled)
				{
					RunSharedServiceMonitorIteration(application);
				}
				num = application.SharedServiceMonitoringInterval;
			}
			if (num > 0)
			{
				if (num <= 30)
				{
					num = 30;
				}
				Timer timer = null;
				lock (imsQueryInternalComponent.componentStateChangeMutex)
				{
					timer = imsQueryInternalComponent.sharedServiceMonitorTimer;
				}
				timer?.Change(num * 1000, -1);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(8447638u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Shared service health monitoring stopped due to unexpected exception: " + Logs.ExceptionInfo(ex3));
		}
	}

	public void LogFlowInfo(Guid appId, string correlationId, string queryTerm, string flowName, int flowExecutionTime, string machineName)
	{
		Events.SearchFlowDone(appId.ToString(), correlationId, queryTerm, flowName, flowExecutionTime, machineName);
		ULS.SendTraceTag(922563u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, $"eventSearchFlowDone: {appId.ToString()}, {flowName}, {flowExecutionTime}, {machineName}. ");
	}

	public void LogOperatorsInfo(Guid appId, string queryTerm, string flowName, string operatorName, int operatorExecutionTime, string machineName)
	{
		Events.SearchOperatorDone(appId.ToString(), queryTerm, flowName, operatorName, operatorExecutionTime, machineName);
		ULS.SendTraceTag(931998u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, $"eventSearchOperatorDone: {appId.ToString()}, {flowName}, {operatorName}, {operatorExecutionTime}, {machineName}. ");
	}

	public void LogIndexLookupInfo(Guid applicationId, string correlationId, int totalQueryTimeMs, string queryTree)
	{
		Events.IndexLookupDone(applicationId.ToString(), string.IsNullOrEmpty(correlationId) ? Guid.Empty.ToString() : correlationId, totalQueryTimeMs, queryTree);
		ULS.SendTraceTag(931999u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, $"eventIndexLookupDone: {applicationId.ToString()}, {correlationId}, {totalQueryTimeMs}. ");
	}

	private void ConfigureServiceHostForWinAuth(ServiceHostBase service, int connectionRetries)
	{
		int num = 0;
		do
		{
			string empty = string.Empty;
			try
			{
				SPServiceHostOperations.Configure(service, (SPServiceAuthenticationMode)0);
				ULS.SendTraceTag(2199758u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Configured service host successfully");
				break;
			}
			catch (SqlException ex)
			{
				empty = ex.Message;
				num = HandleSqlError(connectionRetries, num);
			}
			catch (InvalidOperationException ex2)
			{
				empty = ex2.Message;
				num = HandleSqlError(connectionRetries, num);
			}
			if (num == 0)
			{
				string componentFailingMessage = "Unable to configure service host. SQL Server unavailable? Gave up." + empty;
				HandleExceptionAndFailComponent(componentFailingMessage, null);
				break;
			}
		}
		while (!stopping.WaitOne(TimeSpan.FromMilliseconds(1000.0)));
	}

	private static int HandleSqlError(int connectionRetries, int iteration)
	{
		ULS.SendTraceTag(2199759u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Unable to configure service host. SQL Server unavailable? Retrying...");
		if (connectionRetries >= 0 && iteration == connectionRetries)
		{
			return 0;
		}
		iteration++;
		return iteration;
	}

	private void HandleExceptionAndFailComponent(string componentFailingMessage, Exception e)
	{
		ICommunicationObject communicationObject = null;
		lock (componentStateChangeMutex)
		{
			communicationObject = serviceHostLocalMonitoring;
			serviceHostLocalMonitoring = null;
			serviceHostLocalMonitoringStarted = false;
			serviceHostHttpEndpointStarted = false;
		}
		if (communicationObject != null)
		{
			SafeAbort(communicationObject, "ImsQueryInternalComponent.ServiceHostLocalMonitoring");
		}
		ICommunicationObject communicationObject2 = null;
		lock (componentStateChangeMutex)
		{
			communicationObject2 = serviceHost;
			serviceHost = null;
			serviceHostStarted = false;
		}
		if (communicationObject2 != null)
		{
			SafeAbort(communicationObject2, "ImsQueryInternalComponent.ServiceHost");
			SendServiceStoppedEvent();
		}
		Timer timer = null;
		lock (componentStateChangeMutex)
		{
			timer = sharedServiceMonitorTimer;
			sharedServiceMonitorTimer = null;
		}
		timer?.Dispose();
		if (e != null)
		{
			SearchFoundationEvents.SendUnableToStartServiceEvent(serviceEndpoint, e.Message);
			ULS.SendTraceTag(2199760u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + componentFailingMessage + " " + e);
			((AbstractContainerManaged)this).ComponentRequestingFailed(componentFailingMessage, e);
		}
		else
		{
			SearchFoundationEvents.SendUnableToStartServiceEvent(serviceEndpoint, componentFailingMessage);
			ULS.SendTraceTag(2199761u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + componentFailingMessage);
			((AbstractContainerManaged)this).ComponentRequestingFailed(componentFailingMessage);
		}
	}

	private void CleanupComponent()
	{
		bool flag = false;
		bool flag2 = false;
		ICommunicationObject communicationObject = null;
		ICommunicationObject communicationObject2 = null;
		Timer timer = null;
		lock (componentStateChangeMutex)
		{
			flag = serviceHostLocalMonitoringStarted;
			flag2 = serviceHostStarted;
			communicationObject = serviceHostLocalMonitoring;
			communicationObject2 = serviceHost;
			timer = sharedServiceMonitorTimer;
			serviceHostLocalMonitoringStarted = false;
			serviceHostStarted = false;
			serviceHostLocalMonitoring = null;
			serviceHost = null;
			sharedServiceMonitorTimer = null;
		}
		if (flag && communicationObject != null)
		{
			SafeClose(communicationObject, "ImsQueryInternalComponent.ServiceHostLocalMonitoring");
		}
		if (flag2 && communicationObject2 != null)
		{
			try
			{
				bihConsumerObject.BehaveAndThrow("ImsQueryInternalComponent::CleanupComponent", new Exception());
				communicationObject2.Close(TimeSpan.FromSeconds(1.0));
				SendServiceStoppedEvent();
				stopping.Set();
			}
			catch (Exception ex)
			{
				SearchFoundationEvents.SendUnableToStopServiceEvent(serviceEndpoint, ex.Message);
				ULS.SendTraceTag(2199762u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Unable to close WCF service " + ex);
			}
		}
		timer?.Dispose();
	}

	private void SendServiceStartedEvent()
	{
		if (!serviceStarted)
		{
			serviceStarted = true;
			SearchFoundationEvents.SendServiceStartedEvent(serviceEndpoint);
		}
	}

	private void SendServiceStoppedEvent()
	{
		if (serviceStarted)
		{
			serviceStarted = false;
			SearchFoundationEvents.SendServiceStoppedEvent(serviceEndpoint);
		}
	}

	private void GetNodeNameAndServiceEndpoint()
	{
		nodeName = ((nodeLocal == null) ? "UnknownComponent" : nodeLocal.NodeProperties["Node.Name"].ToString());
		serviceEndpoint = string.Format(CultureInfo.CurrentCulture, "net.tcp://{0}/ImsQueryInternal", new object[1] { Dns.GetHostName() });
	}

	private void GetConstellation()
	{
		if (nodeLocal != null && nodeLocal.NodeProperties.TryGetValue("Managed.Node.SystemName", out var value))
		{
			constellation = value as string;
		}
		if (constellation == null)
		{
			constellation = string.Empty;
		}
	}

	internal static void SafeAbort(ICommunicationObject communicationObject, string message)
	{
		if (communicationObject != null && communicationObject.State != CommunicationState.Closed)
		{
			try
			{
				communicationObject.Abort();
			}
			catch (CommunicationException ex)
			{
				ULS.SendTraceTag(4515472u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Exception when aborting communication object " + message + ": " + Logs.FormatException((Exception)ex));
			}
			catch (TimeoutException ex2)
			{
				ULS.SendTraceTag(4515473u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Timeout when aborting communication object " + message + ": " + Logs.FormatException((Exception)ex2));
			}
			catch (ObjectDisposedException ex3)
			{
				ULS.SendTraceTag(4515474u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Object already disposed when aborting communication object " + message + ": " + Logs.FormatException((Exception)ex3));
			}
		}
	}

	internal static void SafeClose(ICommunicationObject communicationObject, string message)
	{
		if (communicationObject == null || communicationObject.State == CommunicationState.Closed)
		{
			return;
		}
		try
		{
			if (communicationObject.State == CommunicationState.Faulted)
			{
				communicationObject.Abort();
				return;
			}
			try
			{
				communicationObject.Close();
				communicationObject = null;
			}
			catch (CommunicationObjectFaultedException ex)
			{
				ULS.SendTraceTag(4515475u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Exception (already in faulted state) when closing communication object " + message + ": " + Logs.FormatException((Exception)ex));
			}
			catch (CommunicationObjectAbortedException ex2)
			{
				communicationObject = null;
				ULS.SendTraceTag(4515476u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Exception (already in aborted state) when closing communication object " + message + ": " + Logs.FormatException((Exception)ex2));
			}
			catch (CommunicationException ex3)
			{
				ULS.SendTraceTag(4515477u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Exception when closing communication object " + message + ": " + Logs.FormatException((Exception)ex3));
			}
			catch (TimeoutException ex4)
			{
				ULS.SendTraceTag(4515478u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Timeout when closing communication object " + message + ": " + Logs.FormatException((Exception)ex4));
			}
			catch (ObjectDisposedException ex5)
			{
				communicationObject = null;
				ULS.SendTraceTag(4515479u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Exception (already disposed) when closing communication object " + message + ": " + Logs.FormatException((Exception)ex5));
			}
			finally
			{
				communicationObject?.Abort();
			}
		}
		catch (CommunicationException ex6)
		{
			ULS.SendTraceTag(4515480u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Exception when aborting communication object " + message + ": " + Logs.FormatException((Exception)ex6));
		}
		catch (TimeoutException ex7)
		{
			ULS.SendTraceTag(4515481u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Timeout when aborting communication object " + message + ": " + Logs.FormatException((Exception)ex7));
		}
		catch (ObjectDisposedException ex8)
		{
			ULS.SendTraceTag(4515482u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Object already disposed when aborting communication object " + message + ": " + Logs.FormatException((Exception)ex8));
		}
	}
}
