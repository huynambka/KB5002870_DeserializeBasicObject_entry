using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "2EDFC4CC-EB1A-4D3B-92D4-B3EAFA35E08D")]
internal class PlanAssignmentIntervalObjectFactory : ResourcePlanObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		ResourcePlan plan;
		object[] resourcePlan = GetResourcePlan(objectId, out plan);
		if (plan != null && resourcePlan != null && resourcePlan.Length == 2)
		{
			Guid? guid = resourcePlan[0] as Guid?;
			DateTime? dateTime = resourcePlan[1] as DateTime?;
			if (guid.HasValue && dateTime.HasValue)
			{
				PlanAssignment byGuid = plan.Assignments.GetByGuid(guid.Value);
				if (byGuid != null)
				{
					return byGuid.Intervals.GetByStart(dateTime.Value);
				}
			}
		}
		return null;
	}
}
