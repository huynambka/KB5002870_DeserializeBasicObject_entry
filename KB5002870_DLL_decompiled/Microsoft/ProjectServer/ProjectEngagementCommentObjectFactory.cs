using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "dc5fafb3-494c-4d6e-8f48-b78078f348ba")]
public class ProjectEngagementCommentObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
		if (array != null && array.Length == 3)
		{
			PublishedProject byGuid = ProjectCollection.Instance.GetByGuid(array[0]);
			ProjectEngagement byGuid2 = byGuid.Engagements.GetByGuid(array[1]);
			return byGuid2.Comments.GetByGuid(array[2]);
		}
		return null;
	}
}
