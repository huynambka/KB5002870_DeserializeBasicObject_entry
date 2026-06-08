using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "09BF471D-8518-43B1-A153-3FEC40DA1F05")]
internal class DraftTaskObjectFactory : DraftProjectSubObjectFactory
{
	protected override object GetSubObjectByGuid(DraftProject project, Guid subObjectId)
	{
		return project.Tasks.GetByGuid(subObjectId);
	}
}
