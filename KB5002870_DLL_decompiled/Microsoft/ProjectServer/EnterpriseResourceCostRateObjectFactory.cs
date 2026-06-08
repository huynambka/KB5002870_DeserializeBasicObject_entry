using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "19c72bdd-e9c4-4f58-adb1-ffba267954df")]
internal class EnterpriseResourceCostRateObjectFactory : EnterpriseResourceCostRateTableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		object[] array = PJClientCallable<UpdateTracker>.PartiallySplitIds(objectId, 1);
		EnterpriseResourceCostRateTable enterpriseResourceCostRateTable = (EnterpriseResourceCostRateTable)base.GetObjectById((string)array[0]);
		return enterpriseResourceCostRateTable.CostRates.GetByDate((DateTime)array[1]);
	}
}
