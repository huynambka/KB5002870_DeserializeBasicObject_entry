using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "9C4EAE5B-CAEE-478D-9B90-0C355E0A1BAC")]
internal class DraftTaskLinkObjectFactory : DraftProjectSubObjectFactory
{
	protected override object GetSubObjectByGuid(DraftProject project, Guid subObjectId)
	{
		return project.TaskLinks.GetByGuid(subObjectId);
	}
}
