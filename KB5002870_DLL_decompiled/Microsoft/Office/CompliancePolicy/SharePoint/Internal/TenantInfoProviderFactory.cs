using System;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class TenantInfoProviderFactory : ITenantInfoProviderFactory
{
	public ITenantInfoProvider CreateTenantInfoProvider(TenantContext tenantContext, Workload workload)
	{
		if (tenantContext == null)
		{
			throw new ArgumentNullException("tenantContext");
		}
		if (string.IsNullOrEmpty(tenantContext.TenantContextInfo))
		{
			throw new ArgumentNullException("TenantContextInfo");
		}
		return new TenantInfoProvider(tenantContext.TenantContextInfo, workload);
	}

	public ITenantInfoProvider CreateTenantInfoProviderForCustomClassificationFileSync(TenantContext tenantContext, Workload workload)
	{
		if (tenantContext == null)
		{
			throw new ArgumentNullException("tenantContext");
		}
		return new SPPolicyFileSyncTenantInfoProvider(tenantContext.TenantContextInfo);
	}

	public ITenantInfoProvider CreateTenantInfoProviderForTenantPolicyConfigFileSync(TenantContext tenantContext, Workload workload)
	{
		throw new NotImplementedException("CreateTenantInfoProviderForTenantPolicyConfigFileSync");
	}
}
