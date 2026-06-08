using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public sealed class SyncAgentContext : SyncAgentContextBase
{
	public IPolicyConfigProviderManager PolicyConfigProviderFactory { get; private set; }

	internal IPolicySyncWebserviceClientFactory SyncSvcClientFactory { get; private set; }

	internal BindingResolutionProvider BindingResolutionProvider { get; private set; }

	public SyncAgentContext(SyncAgentConfiguration config, ICredentialsFactory credentialFactory, ITenantInfoProviderFactory tenantInfoProviderFactory, IPolicyConfigProviderManager policyConfigProviderFactory, HostStateProvider hostStateProvider, ExecutionLog logProvider, IMonitoringNotification monitorProvider, PerfCounterProvider perfCounterProvider)
		: this(config, new PolicySyncWebserviceClientFactory(logProvider), credentialFactory, tenantInfoProviderFactory, policyConfigProviderFactory, hostStateProvider, logProvider, new JobFactory(), monitorProvider, perfCounterProvider)
	{
	}

	public SyncAgentContext(SyncAgentConfiguration config, ICredentialsFactory credentialFactory, ITenantInfoProviderFactory tenantInfoProviderFactory, IPolicyConfigProviderManager policyConfigProviderFactory, HostStateProvider hostStateProvider, ExecutionLog logProvider, IMonitoringNotification monitorProvider, PerfCounterProvider perfCounterProvider, object syncAgentHost, BindingResolutionProvider bindingResolutionProvider)
		: this(config, new PolicySyncWebserviceClientFactory(logProvider), credentialFactory, tenantInfoProviderFactory, policyConfigProviderFactory, hostStateProvider, logProvider, new JobFactory(), monitorProvider, perfCounterProvider, syncAgentHost, bindingResolutionProvider)
	{
	}

	internal SyncAgentContext(SyncAgentConfiguration config, IPolicySyncWebserviceClientFactory syncSvcClientFactory, ICredentialsFactory credentialFactory, ITenantInfoProviderFactory tenantInfoProviderFactory, IPolicyConfigProviderManager policyConfigProviderFactory, HostStateProvider hostStateProvider, ExecutionLog logProvider, IJobFactory jobFactory, IMonitoringNotification monitorProvider, PerfCounterProvider perfCounterProvider, object syncAgentHost = null, BindingResolutionProvider bindingResolutionProvider = null)
		: base(config, credentialFactory, tenantInfoProviderFactory, hostStateProvider, logProvider, jobFactory, monitorProvider, perfCounterProvider, syncAgentHost)
	{
		ArgumentValidator.ThrowIfNull("syncSvcClientFactory", syncSvcClientFactory);
		ArgumentValidator.ThrowIfNull("policyConfigProviderFactory", policyConfigProviderFactory);
		SyncSvcClientFactory = syncSvcClientFactory;
		PolicyConfigProviderFactory = policyConfigProviderFactory;
		if (bindingResolutionProvider != null)
		{
			BindingResolutionProvider = bindingResolutionProvider;
			BindingResolutionProvider.SyncAgentContext = this;
		}
	}
}
