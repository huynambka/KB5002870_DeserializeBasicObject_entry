using System;
using System.Data;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ResourcePlanMigrateMessage
{
	public Guid ProjectUid { get; private set; }

	public DataSet ResourcePlanDataSet { get; private set; }

	public ResourcePlanMigrateMessage(Guid projectUid, DataSet resourcePlanDataSet)
	{
		ProjectUid = projectUid;
		ResourcePlanDataSet = resourcePlanDataSet;
	}
}
