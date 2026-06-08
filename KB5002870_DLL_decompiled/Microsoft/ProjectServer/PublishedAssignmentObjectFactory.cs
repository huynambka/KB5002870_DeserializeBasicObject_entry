using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "C314F661-652F-4034-882D-06FA0DC6089B")]
internal class PublishedAssignmentObjectFactory : PublishedProjectSubObjectFactory
{
	protected override object GetSubObjectByGuid(PublishedProject project, Guid subObjectId)
	{
		return project.Assignments.GetByGuid(subObjectId);
	}
}
