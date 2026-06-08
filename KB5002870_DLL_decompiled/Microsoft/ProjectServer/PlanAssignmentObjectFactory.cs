using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "876698F0-3ADA-413F-B24E-ED16B10A4E21")]
internal class PlanAssignmentObjectFactory : ResourcePlanObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		ResourcePlan plan;
		object[] resourcePlan = GetResourcePlan(objectId, out plan);
		if (plan != null && resourcePlan != null && resourcePlan.Length == 1)
		{
			Guid? guid = resourcePlan[0] as Guid?;
			if (guid.HasValue)
			{
				return plan.Assignments.GetByGuid(guid.Value);
			}
		}
		return null;
	}
}
