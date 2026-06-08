using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "2c7d0f1f-b425-4767-9631-210bea965545")]
internal class ProjectEngagementTimephasedPeriodObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		object[] array = PJClientCallable<UpdateTracker>.SplitIds(objectId);
		if (array != null && array.Length == 7)
		{
			PublishedProject byGuid = ProjectCollection.Instance.GetByGuid((Guid)array[0]);
			ProjectEngagement byGuid2 = byGuid.Engagements.GetByGuid((Guid)array[1]);
			ProjectEngagementTimephasedCollection timephased = byGuid2.GetTimephased((DateTime)array[2], (DateTime)array[3], (TimeScaleClass.TimeScale)(int)array[4], (EngagementContourType)array[5]);
			return timephased.GetByStart((DateTime)array[6]);
		}
		return null;
	}
}
