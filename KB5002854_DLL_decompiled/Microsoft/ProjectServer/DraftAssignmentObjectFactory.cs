using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "2FFAD55B-47BD-44B8-9FC7-CE657B17F037")]
internal class DraftAssignmentObjectFactory : DraftProjectSubObjectFactory
{
	protected override object GetSubObjectByGuid(DraftProject project, Guid subObjectId)
	{
		return project.Assignments.GetByGuid(subObjectId);
	}
}
