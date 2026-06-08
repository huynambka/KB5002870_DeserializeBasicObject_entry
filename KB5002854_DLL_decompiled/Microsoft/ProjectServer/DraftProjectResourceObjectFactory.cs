using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "74D0D979-0E6B-41A9-A8E5-1DFA14395F75")]
internal class DraftProjectResourceObjectFactory : DraftProjectSubObjectFactory
{
	protected override object GetSubObjectByGuid(DraftProject project, Guid subObjectId)
	{
		return project.ProjectResources.GetByGuid(subObjectId);
	}
}
