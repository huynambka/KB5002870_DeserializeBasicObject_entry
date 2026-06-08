using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "828257f3-3dce-447f-80df-f52dc26fa4e2")]
public class ResourceEngagementCommentObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
		if (array != null && array.Length == 3 && ResourceEngagementObjectFactory.TryFindEngagement(array[1], array[0], out var result))
		{
			return result.Comments.GetByGuid(array[2]);
		}
		return null;
	}
}
