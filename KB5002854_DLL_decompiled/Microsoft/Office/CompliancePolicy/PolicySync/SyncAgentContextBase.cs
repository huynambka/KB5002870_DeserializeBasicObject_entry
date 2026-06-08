using Microsoft.Office.CompliancePolicy.Monitor;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public abstract class SyncAgentContextBase
{
	public SyncAgentConfiguration SyncAgentConfig { get; internal set; }

	public ICredentialsFactory CredentialFactory { get; private set; }

	public ITenantInfoProviderFactory TenantInfoProviderFactory { get; private set; }

	public HostStateProvider HostStateProvider { get; private set; }

	public ExecutionLog LogProvider { get; private set; }

	public IMonitoringNotification MonitorProvider { get; private set; }

	public object SyncAgentHost { get; private set; }

	internal IJobFactory JobFactory { get; private set; }

	internal PerfCounterProvider PerfCounterProvider { get; private set; }

	internal SyncAgentContextBase(SyncAgentConfiguration config, ICredentialsFactory credentialFactory, ITenantInfoProviderFactory tenantInfoProviderFactory, HostStateProvider hostStateProvider, ExecutionLog logProvider, IJobFactory jobFactory, IMonitoringNotification monitorProvider, PerfCounterProvider perfCounterProvider, object syncAgentHost = null)
	{
		ArgumentValidator.ThrowIfNull("hostStateProvider", hostStateProvider);
		ArgumentValidator.ThrowIfNull("logProvider", logProvider);
		ArgumentValidator.ThrowIfNull("jobFactory", jobFactory);
		ArgumentValidator.ThrowIfNull("credentialFactory", credentialFactory);
		ArgumentValidator.ThrowIfNull("tenantInfoProviderFactory", tenantInfoProviderFactory);
		ArgumentValidator.ThrowIfNull("monitorProvider", monitorProvider);
		ArgumentValidator.ThrowIfNull("perfCounterProvider", perfCounterProvider);
		ArgumentValidator.ThrowIfNull("config", config);
		SyncAgentConfig = config;
		CredentialFactory = credentialFactory;
		TenantInfoProviderFactory = tenantInfoProviderFactory;
		HostStateProvider = hostStateProvider;
		LogProvider = logProvider;
		JobFactory = jobFactory;
		MonitorProvider = monitorProvider;
		PerfCounterProvider = perfCounterProvider;
		SyncAgentHost = syncAgentHost;
	}
}
