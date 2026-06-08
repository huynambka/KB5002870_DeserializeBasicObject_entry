using System;
using System.Net.Http;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public sealed class FileSyncAgentContext : SyncAgentContextBase
{
	public IFileSyncStoreFacade FileSyncStore { get; private set; }

	public HttpMessageHandler CustomHttpMessageHandler { get; private set; }

	public FileSyncAgentContext(ICredentialsFactory credentialFactory, ITenantInfoProviderFactory tenantInfoProviderFactory, HostStateProvider hostStateProvider, ExecutionLog logProvider, IMonitoringNotification monitorProvider, PerfCounterProvider perfCounterProvider, IFileSyncStoreFacade fileSyncStore, Workload workload)
		: this(credentialFactory, tenantInfoProviderFactory, hostStateProvider, logProvider, monitorProvider, perfCounterProvider, null, fileSyncStore, workload)
	{
	}

	public FileSyncAgentContext(ICredentialsFactory credentialFactory, ITenantInfoProviderFactory tenantInfoProviderFactory, HostStateProvider hostStateProvider, ExecutionLog logProvider, IMonitoringNotification monitorProvider, PerfCounterProvider perfCounterProvider, IFileSyncStoreFacade fileSyncStore, Workload workload, object syncAgentHost)
		: this(credentialFactory, tenantInfoProviderFactory, hostStateProvider, logProvider, monitorProvider, perfCounterProvider, null, fileSyncStore, workload, syncAgentHost)
	{
	}

	internal FileSyncAgentContext(ICredentialsFactory credentialFactory, ITenantInfoProviderFactory tenantInfoProviderFactory, HostStateProvider hostStateProvider, ExecutionLog logProvider, IMonitoringNotification monitorProvider, PerfCounterProvider perfCounterProvider, HttpMessageHandler customHttpMessageHandler, IFileSyncStoreFacade fileSyncStore, Workload workload, object syncAgentHost = null)
		: base(GetFileSyncDefaultAgentConfiguration(workload), credentialFactory, tenantInfoProviderFactory, hostStateProvider, logProvider, new JobFactory(), monitorProvider, perfCounterProvider, syncAgentHost)
	{
		ArgumentValidator.ThrowIfNull("fileSyncStore", fileSyncStore);
		FileSyncStore = fileSyncStore;
		CustomHttpMessageHandler = customHttpMessageHandler;
	}

	internal static SyncAgentConfiguration GetFileSyncDefaultAgentConfiguration(Workload workload)
	{
		return new SyncAgentConfiguration(3, workload, asyncCallSyncSvc: false, 10, 1, 1, TimeSpan.FromSeconds(15.0), 5, 1000, reEnqueueNonSuccessWorkItem: true, TimeSpan.FromSeconds(30.0), null, string.Empty, enablePolicyApplication: false, TimeSpan.FromSeconds(30.0), TimeSpan.FromMinutes(5.0), enableMonitor: true, string.Empty);
	}
}
