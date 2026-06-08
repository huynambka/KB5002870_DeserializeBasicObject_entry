using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "4080D929-862E-4D4A-9F9E-A9F7EA4DB16F")]
internal class PublishedProjectResourceObjectFactory : PublishedProjectSubObjectFactory
{
	protected override object GetSubObjectByGuid(PublishedProject project, Guid subObjectId)
	{
		return project.ProjectResources.GetByGuid(subObjectId);
	}
}
