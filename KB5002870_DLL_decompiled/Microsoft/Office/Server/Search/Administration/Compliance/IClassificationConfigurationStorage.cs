using System;
using Microsoft.Office.CompliancePolicy.Classification;

namespace Microsoft.Office.Server.Search.Administration.Compliance;

public interface IClassificationConfigurationStorage
{
	TenantClassificationConfiguration GetConfiguration(Guid tenantId, Guid siteSubscriptionId);

	void UpdateConfiguration(TenantClassificationConfiguration config);

	void DeleteConfiguration(Guid tenantId, Guid siteSubscriptionId);
}
