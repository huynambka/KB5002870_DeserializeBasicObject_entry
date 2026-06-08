using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "67f95f48-7492-4d90-84f7-5fa2f138240b")]
internal class ProjectEngagementObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		ProjectEngagement result = null;
		Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
		if (array != null && array.Length == 2)
		{
			Guid uid = array[0];
			Guid uid2 = array[1];
			Project byGuid = ProjectCollection.Instance.GetByGuid(uid);
			result = byGuid.Engagements.GetByGuid(uid2);
		}
		return result;
	}
}
