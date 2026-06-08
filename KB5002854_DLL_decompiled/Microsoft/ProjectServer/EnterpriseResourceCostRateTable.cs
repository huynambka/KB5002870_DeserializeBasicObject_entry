using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "ed6883c3-c5e8-491c-8893-b030dd04ba20", ObjectIdentityPropertyName = "ObjectId", ObjectUrlPathPropertyName = "UrlPath", FactoryType = typeof(EnterpriseResourceCostRateTableObjectFactory))]
public class EnterpriseResourceCostRateTable : CostRateTable
{
	[ClientCallableProperty]
	public new CostRateTableName Name => base.Name;

	[ClientCallableProperty]
	public new EnterpriseResourceCostRateCollection CostRates => (EnterpriseResourceCostRateCollection)base.CostRates;

	internal EnterpriseResourceCostRateTable(CostRateTableName name, IEnumerable<ICostRateData> costRateData, EnterpriseResourceCostRateTableCollection parentCollection)
		: base(name, costRateData, parentCollection)
	{
	}

	protected override CostRateCollection MakeCostRateCollection(IEnumerable<ICostRateData> costRateData, CostRateTable parentTable)
	{
		return new EnterpriseResourceCostRateCollection(costRateData, (EnterpriseResourceCostRateTable)parentTable);
	}
}
