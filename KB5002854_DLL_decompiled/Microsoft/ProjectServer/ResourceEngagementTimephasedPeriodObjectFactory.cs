using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "66a6b131-ba6d-49ca-a57d-f472348196d4")]
internal class ResourceEngagementTimephasedPeriodObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		object[] array = PJClientCallable<UpdateTracker>.SplitIds(objectId);
		if (array != null && array.Length == 8 && ResourceEngagementObjectFactory.TryFindEngagement((Guid)array[1], (Guid)array[0], out var result))
		{
			ResourceEngagementTimephasedCollection timephased = result.GetTimephased((DateTime)array[2], (DateTime)array[3], (TimeScaleClass.TimeScale)(int)array[4], (EngagementContourType)array[5]);
			return timephased.GetByStart((DateTime)array[6]);
		}
		return null;
	}
}
