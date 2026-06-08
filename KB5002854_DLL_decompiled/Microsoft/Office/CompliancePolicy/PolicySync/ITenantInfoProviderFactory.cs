using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public interface ITenantInfoProviderFactory
{
	ITenantInfoProvider CreateTenantInfoProvider(TenantContext tenantContext, Workload workload);

	ITenantInfoProvider CreateTenantInfoProviderForCustomClassificationFileSync(TenantContext tenantContext, Workload workload);

	ITenantInfoProvider CreateTenantInfoProviderForTenantPolicyConfigFileSync(TenantContext tenantContext, Workload workload);
}
