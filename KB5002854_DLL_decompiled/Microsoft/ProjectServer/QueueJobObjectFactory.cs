using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "40BD1A29-59CF-4489-86C0-E7C685D52F4C")]
internal class QueueJobObjectFactory : PublishedProjectSubObjectFactory
{
	protected override object GetSubObjectByGuid(PublishedProject project, Guid subObjectId)
	{
		return project.QueueJobs.DemandByGuid(subObjectId, addToCollection: false);
	}
}
