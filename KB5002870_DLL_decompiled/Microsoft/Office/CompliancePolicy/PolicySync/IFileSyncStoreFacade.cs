using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public interface IFileSyncStoreFacade
{
	ITenantInfoProvider TenantInfoProvider { get; set; }

	bool SaveTenantPolicyConfig(Guid tenantId, TenantPolicyConfig contentToSave);

	bool SaveCustomClassifications(Guid tenantId, CustomClassificationsConfig contentToSave);

	bool SaveFullContentConfig(Guid tenantId, FullContentConfig contentToSave);

	bool DeleteExistingCustomClassifications(Guid tenantId);

	bool DeleteExistingTenantPolicyConfig(Guid tenantId);

	bool DeleteExistingFullContentConfig(Guid tenantId);
}
