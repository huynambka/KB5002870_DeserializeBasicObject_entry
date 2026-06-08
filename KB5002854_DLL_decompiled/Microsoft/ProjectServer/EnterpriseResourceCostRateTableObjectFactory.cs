using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "24a50d09-b81d-47a5-8588-c2c051dfd6a6")]
internal class EnterpriseResourceCostRateTableObjectFactory : EnterpriseResourceObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		object[] array = PJClientCallable<UpdateTracker>.PartiallySplitIds(objectId, 1);
		EnterpriseResource enterpriseResource = (EnterpriseResource)base.GetObjectById((string)array[0]);
		return enterpriseResource.CostRateTables.GetByName((CostRateTableName)(int)array[1]);
	}
}
