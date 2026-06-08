using System;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "7A215396-6B09-4B16-B3AD-969C191C3A41")]
internal class ResourcePlanObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		GetResourcePlan(objectId, out var plan);
		return plan;
	}

	protected object[] GetResourcePlan(string objectId, out ResourcePlan plan)
	{
		plan = null;
		object[] result = null;
		object[] array = PJClientCallable<UpdateTracker>.SplitIds(objectId);
		if (array != null && array.Length >= 4)
		{
			Guid? guid = array[0] as Guid?;
			DateTime? dateTime = array[1] as DateTime?;
			DateTime? dateTime2 = array[2] as DateTime?;
			int? num = array[3] as int?;
			if (guid.HasValue && dateTime.HasValue && dateTime2.HasValue && num.HasValue && Enum.IsDefined(typeof(TimeScaleClass.TimeScale), (short)num.Value))
			{
				TimeScaleClass.TimeScale timeScale = (TimeScaleClass.TimeScale)num.Value;
				PublishedProject byGuid = ProjectCollection.Instance.GetByGuid(guid.Value);
				if (byGuid != null)
				{
					plan = byGuid.GetResourcePlan(dateTime.Value, dateTime2.Value, timeScale);
					if (plan != null && array.Length > 4)
					{
						result = array.Skip(4).ToArray();
					}
				}
			}
		}
		return result;
	}
}
