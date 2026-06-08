using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "2773CD35-DFF7-43C7-BCA4-FB00AE582FB4")]
internal class PublishedTaskObjectFactory : PublishedProjectSubObjectFactory
{
	protected override object GetSubObjectByGuid(PublishedProject project, Guid subObjectId)
	{
		return project.Tasks.GetByGuid(subObjectId);
	}
}
