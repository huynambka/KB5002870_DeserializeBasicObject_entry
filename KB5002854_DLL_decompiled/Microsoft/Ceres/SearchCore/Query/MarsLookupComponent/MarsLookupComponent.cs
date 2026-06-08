using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Services.Management;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.CoreServices.Services.Registration;
using Microsoft.Ceres.CoreServices.Transport;
using Microsoft.Ceres.CoreServices.Utils.Azure.TenantRouting;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.GenerationController;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent;

[DynamicComponent]
public class MarsLookupComponent : AbstractContainerManaged, IInjectionResolved, IGenerationControllerGlobalListener
{
	private sealed class SchemaAndQueryStateMutex
	{
	}

	private sealed class RegistrationMutex
	{
	}

	private const int QueryRetries = 1;

	private const int MaxHits = 10000;

	private const string CheckRoutingClientKillswitchLabel = "CheckRoutingClientKillswitch";

	private static readonly Guid CheckRoutingClientKillswitch = new Guid("7A1A637E-C30F-464F-8C73-DD5F3843938B");

	private static readonly TimeSpan fragmentMissingGracePeriod = TimeSpan.FromMinutes(1.0);

	private MarsLookupService lookupService;

	private QueryDispatcher queryDispatcher;

	private readonly QueryExecutor queryExecutor;

	private IndexSystemsQueryExecutor indexSystemsQueryExecutor;

	private QuerySystemState currentState = new QuerySystemState();

	private static readonly LogContext log = new LogContext(typeof(MarsLookupComponent));

	private IEvaluatorBinder marsLookupEvaluatorBinder;

	private ISchemaCatalog schemaCatalog;

	private ISettingsDbConfigurationService routingConfigurationService;

	private readonly QueryDispatchRouter queryDispatchRouter = new QueryDispatchRouter();

	private readonly QueryRoutingService queryRoutingService = new QueryRoutingService();

	private IQueryHealthMonitoringService queryHealthMonitoringService;

	private readonly SchemaAndQueryStateMutex schemaAndQueryStateMutex = new SchemaAndQueryStateMutex();

	private readonly RegistrationMutex registrationMutex = new RegistrationMutex();

	private INodeLocal nodeLocal;

	private IManagementService managementService;

	private bool agentRegistered;

	private MarsLookupAgent lookupAgent;

	private IDLLsLoadedService dllsLoaded;

	private readonly Timer fragmentStatusTimer;

	private ServiceHost serverServiceHost;

	private ServiceHost clientServiceHost;

	private string clientEndpoint;

	private volatile bool stopping;

	private ITenantRoutingClientFactory tenantRoutingClientFactory;

	private readonly object listenerMutex = new object();

	private readonly IList<IQueryConfigurationListener> listeners = new List<IQueryConfigurationListener>();

	private bool routingServiceSignal;

	private Guid applicationId;

	private Timer routingClientListenerTimer;

	[Exposed]
	public IEvaluatorBinder MarsLookupEvaluatorBinder
	{
		get
		{
			InitializeIfNecessary();
			return marsLookupEvaluatorBinder;
		}
	}

	[Injected]
	public INodeLocal NodeLocal
	{
		get
		{
			return nodeLocal;
		}
		set
		{
			LoggingUtils.LogInject(log, (object)value, "NodeLocal", (string)null);
			nodeLocal = value;
			queryRoutingService.SetNodeLocal(nodeLocal);
		}
	}

	[Injected]
	public IDLLsLoadedService DLLsLoadedService
	{
		get
		{
			lock (schemaAndQueryStateMutex)
			{
				return dllsLoaded;
			}
		}
		set
		{
			LoggingUtils.LogInject(log, (object)value, "DLLsLoadedService", (string)null);
			lock (schemaAndQueryStateMutex)
			{
				dllsLoaded = value;
			}
		}
	}

	[Injected(Optional = true)]
	public IManagementService ManagementService
	{
		get
		{
			return managementService;
		}
		set
		{
			LoggingUtils.LogInject(log, (object)value, "ManagementService", (string)null);
			if (value == null)
			{
				UnregisterManagementAgent();
			}
			managementService = value;
			if (value != null)
			{
				RegisterManagementAgent();
			}
		}
	}

	[Exposed(External = true)]
	public IGenerationControllerGlobalListener GenerationControllerListener
	{
		get
		{
			InitializeIfNecessary();
			return (IGenerationControllerGlobalListener)(object)this;
		}
	}

	[Exposed]
	public IComponentHealthService HealthService => lookupService.HealthService;

	[Injected(Optional = true)]
	public ISchemaCatalog SchemaCatalog
	{
		get
		{
			lock (schemaAndQueryStateMutex)
			{
				return schemaCatalog;
			}
		}
		set
		{
			LoggingUtils.LogInject(log, (object)value, "SchemaCatalog", (string)null);
			if (value == null)
			{
				return;
			}
			lock (schemaAndQueryStateMutex)
			{
				schemaCatalog = value;
				if (lookupService != null && schemaCatalog != null)
				{
					UnsafeUpdateSystemState();
				}
			}
		}
	}

	[Injected(Optional = true)]
	public ISettingsDbConfigurationService RoutingConfigurationService
	{
		get
		{
			lock (schemaAndQueryStateMutex)
			{
				return routingConfigurationService;
			}
		}
		set
		{
			lock (schemaAndQueryStateMutex)
			{
				routingConfigurationService = value;
				DbBackedQueryRoutingService dbRouter = ((routingConfigurationService != null) ? new DbBackedQueryRoutingService(routingConfigurationService, () => stopping) : null);
				queryRoutingService.SetDbRouter(dbRouter);
			}
		}
	}

	[Injected(Optional = true)]
	public ITenantRoutingClientFactory TenantRoutingClientFactory
	{
		get
		{
			lock (schemaAndQueryStateMutex)
			{
				return tenantRoutingClientFactory;
			}
		}
		set
		{
			lock (schemaAndQueryStateMutex)
			{
				tenantRoutingClientFactory = value;
			}
			if (InitializationSettings.IsSpo())
			{
				ThreadPool.QueueUserWorkItem(UpdateAzureRoutingService);
			}
		}
	}

	[Injected(Optional = true)]
	public IConstellationEndpointConfiguration FallbackConfiguration
	{
		get
		{
			return queryRoutingService.FallbackConfiguration;
		}
		set
		{
			queryRoutingService.FallbackConfiguration = value;
		}
	}

	[Injected(Optional = true)]
	public IQueryHealthMonitoringService QueryHealthMonitoringService
	{
		get
		{
			return queryHealthMonitoringService;
		}
		set
		{
			LoggingUtils.LogInject(log, (object)value, "QueryHealthMonitoringService", (string)null);
			queryHealthMonitoringService = value;
			SetQueryHealthMonitoringServiceInMarsLookupEvaluatorBinder();
		}
	}

	[Injected(Filter = "(TransportType=Wcf)")]
	public IWcfTransportConfigurator TransportConfigurator { get; set; }

	internal IRegistryWrapper RegistryWrapper { get; set; }

	public override void Activating()
	{
		ULS.SendTraceTag(2401164u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Activating.", new object[0]));
		queryDispatcher.StartWorkers(((AbstractContainerManaged)this).Manager);
		StartWcfServiceProvidedByProcessingEngineComponent();
		CreateMagementAgent(((IComponentManagerCommon)((AbstractContainerManaged)this).Manager).ComponentMetadata.Name);
		lock (schemaAndQueryStateMutex)
		{
			routingClientListenerTimer = new Timer(CheckRoutingClient);
			routingClientListenerTimer.Change(TimeSpan.FromMinutes(1.0), Timeout.InfiniteTimeSpan);
		}
		((AbstractContainerManaged)this).Activating();
	}

	public override void Deactivating()
	{
		ULS.SendTraceTag(8746199u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Deactivating.", new object[0]));
		StopWcfServiceProvidedByProcessingEngineComponent();
		queryDispatcher.StopWorkers();
		Timer timer;
		lock (schemaAndQueryStateMutex)
		{
			timer = routingClientListenerTimer;
			routingClientListenerTimer = null;
		}
		timer?.Dispose();
		((AbstractContainerManaged)this).Deactivating();
	}

	public override void ShuttingDown()
	{
		stopping = true;
	}

	private void UpdateAzureRoutingService(object state)
	{
		try
		{
			AzureBackedQueryRoutingService azureBackedQueryRoutingService = null;
			ITenantRoutingClientFactory val;
			lock (schemaAndQueryStateMutex)
			{
				val = tenantRoutingClientFactory;
			}
			if (val != null)
			{
				while (true)
				{
					try
					{
						ITenantRoutingClient val2 = tenantRoutingClientFactory.Create();
						if (val2 == null)
						{
							ULS.SendTraceTag(17106500u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Tenant routing client factory was unable to create client right now. Will retry");
							goto IL_0132;
						}
						azureBackedQueryRoutingService = new AzureBackedQueryRoutingService(val2, () => stopping);
						azureBackedQueryRoutingService.StartPolling();
						ULS.SendTraceTag(17106501u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Azure routing service created");
						IList<IQueryConfigurationListener> list;
						lock (listenerMutex)
						{
							list = new List<IQueryConfigurationListener>(listeners);
							routingServiceSignal = true;
						}
						foreach (IQueryConfigurationListener item in list)
						{
							item.RoutingServiceConfigured();
						}
					}
					catch (OutOfMemoryException)
					{
						throw;
					}
					catch (ThreadAbortException)
					{
						goto IL_0132;
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(17609798u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Uncaught exception while configuring azure routing service, will retry later. {0}", new object[1] { Logs.FormatException(ex3) });
						goto IL_0132;
					}
					break;
					IL_0132:
					Thread.Sleep(TimeSpan.FromMilliseconds(120000.0));
				}
			}
			else
			{
				ULS.SendTraceTag(17609799u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "NULL service injected as ITenantRoutingClientFactory.");
			}
			queryRoutingService.SetAzureRouter(azureBackedQueryRoutingService);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(17609800u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Uncaught exception while configuring azure routing service, will not create azure routing service. {0}", new object[1] { Logs.FormatException(ex6) });
		}
	}

	private void CheckRoutingClient(object state)
	{
		try
		{
			if (!KillSwitch.IsActivated(CheckRoutingClientKillswitch, "2017-6-9", "CheckRoutingClientKillswitch") && queryRoutingService.IsAzureRoutingClientOutdated())
			{
				ULS.SendTraceTag(23438287u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Outdated routing client detected, recreating azure routing service.");
				UpdateAzureRoutingService(state);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23438288u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Uncaught exception while checking the routing client: {0}", new object[1] { ex });
		}
		routingClientListenerTimer.Change(TimeSpan.FromMinutes(1.0), Timeout.InfiniteTimeSpan);
	}

	[Injected(Multiple = true, Optional = true, Retracted = "RemoveQueryConfigurationListener")]
	public void AddQueryConfigurationListener(IQueryConfigurationListener listener)
	{
		bool flag;
		lock (listenerMutex)
		{
			listeners.Add(listener);
			flag = routingServiceSignal;
		}
		if (flag)
		{
			listener.RoutingServiceConfigured();
		}
	}

	public void RemoveQueryConfigurationListener(IQueryConfigurationListener listener)
	{
		lock (listenerMutex)
		{
			listeners.Remove(listener);
		}
	}

	private void UnsafeUpdateSystemState()
	{
		QuerySystemState querySystemState = new QuerySystemState();
		querySystemState.Configure(schemaCatalog, nodeLocal, currentState);
		currentState = querySystemState;
		lookupService.SwitchSystemState(querySystemState);
	}

	public MarsLookupComponent()
	{
		queryExecutor = new QueryExecutor(this, UnsafeDeactivateCellsForNode);
		fragmentStatusTimer = new Timer(InitiateFragmentStatus, null, fragmentMissingGracePeriod, TimeSpan.FromMilliseconds(-1.0));
	}

	private void SetQueryHealthMonitoringServiceInMarsLookupEvaluatorBinder()
	{
		if (marsLookupEvaluatorBinder != null && queryHealthMonitoringService != null)
		{
			((MarsLookupEvaluatorBinder)(object)marsLookupEvaluatorBinder).QueryHealthMonitoringService = queryHealthMonitoringService;
			ULS.SendTraceTag(2401165u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("The QueryHealthMonitoringService has been injected: " + queryHealthMonitoringService, new object[0]));
		}
	}

	private void InitializeIfNecessary()
	{
		if (lookupService == null)
		{
			Initialize();
		}
	}

	private void Initialize()
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		string text = ((NodeLocal == null) ? string.Empty : ((string)NodeLocal.NodeProperties["Node.Name"]));
		string nodeProperty = GetNodeProperty("Managed.Node.SystemDisplayName");
		applicationId = ((nodeProperty != null) ? new Guid(nodeProperty) : Guid.Empty);
		string nodeProperty2 = GetNodeProperty("Managed.Host.Name");
		string nodeProperty3 = GetNodeProperty("Managed.Node.SystemName");
		queryExecutor.ConstellationName = nodeProperty3;
		string localEndpoint = $"net.tcp://{nodeProperty2}/{nodeProperty3}/{text}/QueryDispatchService";
		clientEndpoint = $"net.tcp://{nodeProperty2}/{nodeProperty3}/{text}/QueryDispatchClient";
		IndexNodeQueryServiceFactory indexNodeQueryServiceFactory = new IndexNodeQueryServiceFactory(localEndpoint, TransportConfigurator);
		indexSystemsQueryExecutor = new IndexSystemsQueryExecutor(this, UnsafeDeactivateCellsForNode, queryDispatchRouter, (IIndexNodeQueryServiceFactory)(object)indexNodeQueryServiceFactory, clientEndpoint);
		lookupService = new MarsLookupService(queryExecutor, indexSystemsQueryExecutor, 1, 10000, text, applicationId, (IRegistryWrapper)(((object)RegistryWrapper) ?? ((object)new RegistryWrapper())), queryRoutingService);
		queryDispatcher = new QueryDispatcher(lookupService, clientEndpoint, TransportConfigurator);
		indexNodeQueryServiceFactory.LocalService = (IIndexNodeQueryService)(object)queryDispatcher;
		queryDispatcher.LocalClient = indexSystemsQueryExecutor.Client;
		lock (schemaAndQueryStateMutex)
		{
			UnsafeUpdateSystemState();
		}
		marsLookupEvaluatorBinder = (IEvaluatorBinder)(object)new MarsLookupEvaluatorBinder((IMarsLookupService)(object)lookupService, () => schemaCatalog);
		SetQueryHealthMonitoringServiceInMarsLookupEvaluatorBinder();
	}

	private string GetNodeProperty(string propertyKey)
	{
		object value;
		return (NodeLocal != null && NodeLocal.NodeProperties.TryGetValue(propertyKey, out value)) ? ((string)value) : null;
	}

	[Injected(Multiple = true, Optional = true, Internal = false, Retracted = "RemoveIndexNodeQueryService")]
	public void AddIndexNodeQueryService(IIndexNodeQueryService status, IServiceProperties properties)
	{
		string text = ((IDictionary<string, object>)properties)["NodeName"] as string;
		ULS.SendTraceTag(2401166u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Injected query service for node:{0}", new object[1] { text }));
		lock (schemaAndQueryStateMutex)
		{
			Guid id = Guid.NewGuid();
			queryExecutor.QueryServices.AddIndexNodeQueryService(status, text, id);
		}
		while (true)
		{
			try
			{
				status.RequestAllStatuses(queryExecutor.Client.ClientId);
				break;
			}
			catch (StaleServiceReferenceException)
			{
				ULS.SendTraceTag(6066842u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Stale query service injected.", new object[0]));
				break;
			}
			catch (ServiceInvocationException)
			{
				ULS.SendTraceTag(6066843u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Got service invocation when requesting new status updates, retrying.", new object[0]));
			}
		}
	}

	public void RemoveIndexNodeQueryService(IIndexNodeQueryService status, IServiceProperties properties)
	{
		string text = ((IDictionary<string, object>)properties)["NodeName"] as string;
		ULS.SendTraceTag(2401167u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Retracted query service for node:{0}", new object[1] { text }));
		lock (schemaAndQueryStateMutex)
		{
			queryExecutor.QueryServices.RemoveIndexNodeQueryService(status, text);
		}
	}

	[Exposed(External = true)]
	public IIndexNodeQueryClient GetIndexNodeQueryClient(IServiceProperties properties)
	{
		return queryExecutor.Client;
	}

	internal void UpdateIndexCellStatuses(IEnumerable<CellStatus> updates)
	{
		lock (schemaAndQueryStateMutex)
		{
			foreach (CellStatus update in updates)
			{
				if (queryExecutor.QueryServices.HasLookupService(update.NodeName))
				{
					currentState.UpdateCellStatus(update);
					continue;
				}
				ULS.SendTraceTag(6066844u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, log.Format("Ignoring status update as there is no lookup service for node {0} at the moment", new object[1] { update.NodeName }));
			}
		}
	}

	internal void UnsafeDeactivateCellsForNode(string indexNode)
	{
		currentState.DeactivateCellsForNode(indexNode);
	}

	internal MarsLookupService GetService()
	{
		return lookupService;
	}

	internal int GetQuerySessionPoolSize()
	{
		return queryExecutor.GetQuerySessionPoolSize();
	}

	internal QuerySystemState GetUpdater()
	{
		return currentState;
	}

	public bool IsResolved()
	{
		lock (schemaAndQueryStateMutex)
		{
			return NodeLocal != null && schemaCatalog != null && dllsLoaded != null;
		}
	}

	public void GenerationUpdated(string indexSystem, GenerationId generationId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		lock (schemaAndQueryStateMutex)
		{
			currentState.GenerationUpdated(indexSystem, generationId);
		}
	}

	private void InitiateFragmentStatus(object notUsed)
	{
		lock (schemaAndQueryStateMutex)
		{
			if (currentState == null)
			{
				fragmentStatusTimer.Change(fragmentMissingGracePeriod, TimeSpan.FromMilliseconds(-1.0));
				return;
			}
			try
			{
				currentState.InitiateMissingFragmentLogging();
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
				fragmentStatusTimer.Change(fragmentMissingGracePeriod, TimeSpan.FromMilliseconds(-1.0));
				ULS.SendTraceTag(2414733u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Exception when initiating logging of missing partitions.", ex3));
			}
		}
	}

	private void StartWcfServiceProvidedByProcessingEngineComponent()
	{
		if (applicationId != Guid.Empty)
		{
			if (serverServiceHost == null)
			{
				StartServiceHost(ref serverServiceHost, queryDispatcher, "QueryDispatchService", typeof(IIndexNodeQueryService));
			}
			if (clientServiceHost == null)
			{
				StartServiceHost(ref clientServiceHost, indexSystemsQueryExecutor.Client, "QueryDispatchClient", typeof(IIndexNodeQueryClient));
			}
		}
	}

	private void StartServiceHost(ref ServiceHost serviceHost, object serviceInstance, string templateName, Type serviceType)
	{
		try
		{
			serviceHost = TransportConfigurator.CreateServiceHost(templateName, serviceInstance, templateName, serviceType);
			serviceHost.Open();
			AddResolver(serviceHost.Description.Endpoints[0]);
			ULS.SendTraceTag(8746200u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Started the WCF service: {0}", new object[1] { serviceHost.Description.Endpoints[0].Address });
		}
		catch (CommunicationException e)
		{
			HandleException("Unable to initialize WCF service", e, ref serverServiceHost);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception e2)
		{
			HandleException("Unknown error when initializing WCF service", e2, ref serverServiceHost);
		}
	}

	private void StopWcfServiceProvidedByProcessingEngineComponent()
	{
		if (serverServiceHost != null)
		{
			StopServiceHost(ref serverServiceHost);
		}
	}

	private void StopServiceHost(ref ServiceHost serviceHost)
	{
		if (serviceHost != null)
		{
			try
			{
				serviceHost.Close(TimeSpan.FromSeconds(1.0));
				serviceHost = null;
				ULS.SendTraceTag(8746201u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Stopped the WCF service");
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(8746202u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "Unable to close WCF service " + Logs.ExceptionInfo(ex3));
				HandleException(ex3.Message, ex3, ref serviceHost);
			}
		}
	}

	private void HandleException(string errorMessage, Exception e, ref ServiceHost serviceHost)
	{
		ULS.SendTraceTag(8746203u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, errorMessage + " " + Logs.ExceptionInfo(e));
		if (serviceHost != null)
		{
			serviceHost.Abort();
			serviceHost = null;
		}
	}

	private static void AddResolver(ServiceEndpoint serviceEndpoint)
	{
		foreach (OperationDescription operation in serviceEndpoint.Contract.Operations)
		{
			DataContractSerializerOperationBehavior dataContractSerializerOperationBehavior = operation.Behaviors.Find<DataContractSerializerOperationBehavior>();
			if (dataContractSerializerOperationBehavior == null)
			{
				dataContractSerializerOperationBehavior = new DataContractSerializerOperationBehavior(operation);
				operation.Behaviors.Add(dataContractSerializerOperationBehavior);
			}
			dataContractSerializerOperationBehavior.DataContractResolver = new InputDataResolver();
		}
	}

	private void CreateMagementAgent(string name)
	{
		InitializeIfNecessary();
		lock (registrationMutex)
		{
			lookupAgent = new MarsLookupAgent(name, lookupService);
		}
		RegisterManagementAgent();
	}

	private void RegisterManagementAgent()
	{
		lock (registrationMutex)
		{
			if (!agentRegistered && lookupAgent != null)
			{
				agentRegistered = true;
				ManagementService.Register((IManagementAgent)(object)lookupAgent);
			}
		}
	}

	private void UnregisterManagementAgent()
	{
		lock (registrationMutex)
		{
			if (agentRegistered && lookupAgent != null)
			{
				agentRegistered = false;
				if (ManagementService != null)
				{
					ManagementService.Unregister((IManagementAgent)(object)lookupAgent);
				}
			}
		}
	}
}
