using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "212abd84-f3f4-4bc1-a5cd-20621367d12e", CollectionChildItemType = typeof(EnterpriseResourceCostRateTable), CollectionIndexerMethodClientName = "GetById")]
public class EnterpriseResourceCostRateTableCollection : CostRateTableCollection, IEnumerable<CostRateTable>, IEnumerable
{
	internal EnterpriseResourceCostRateTableCollection(EnterpriseResource resource)
		: base(GetCostRateDataFromEnterpriseResource(resource), resource)
	{
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, OperationType = OperationType.Read)]
	public new EnterpriseResourceCostRateTable GetById(string id)
	{
		return (EnterpriseResourceCostRateTable)base.GetById(id);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new EnterpriseResourceCostRateTable GetByName(CostRateTableName name)
	{
		return (EnterpriseResourceCostRateTable)base.GetByName(name);
	}

	internal override void RESTfulUpdate()
	{
		((EnterpriseResource)base.ParentObject).Update();
	}

	protected override CostRateTable MakeCostRateTable(CostRateTableName name, IEnumerable<ICostRateData> costRateData, CostRateTableCollection parentCollection)
	{
		return new EnterpriseResourceCostRateTable(name, costRateData, (EnterpriseResourceCostRateTableCollection)parentCollection);
	}

	private static IEnumerable<ICostRateData> GetCostRateDataFromEnterpriseResource(EnterpriseResource resource)
	{
		return from row in resource.ResourceRow.GetResourceRatesRows()
			select new ResourceRateRowAdapter(row);
	}
}
