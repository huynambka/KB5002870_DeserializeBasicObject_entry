using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "017DCA4B-76BA-4736-8139-6AE04CA97EED")]
internal class PublishedTaskLinkObjectFactory : PublishedProjectSubObjectFactory
{
	protected override object GetSubObjectByGuid(PublishedProject project, Guid subObjectId)
	{
		return project.TaskLinks.GetByGuid(subObjectId);
	}
}
