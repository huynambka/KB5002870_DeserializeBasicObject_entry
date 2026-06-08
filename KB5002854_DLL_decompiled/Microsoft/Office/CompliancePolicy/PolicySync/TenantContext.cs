using System;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class TenantContext
{
	public Guid TenantId { get; set; }

	public string TenantContextInfo { get; set; }

	public TenantContext(Guid tenantId, string tenantContextInfo)
	{
		TenantId = tenantId;
		TenantContextInfo = tenantContextInfo;
	}
}
