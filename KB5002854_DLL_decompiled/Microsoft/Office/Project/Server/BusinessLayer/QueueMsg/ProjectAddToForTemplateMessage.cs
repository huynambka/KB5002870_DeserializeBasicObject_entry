using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectAddToForTemplateMessage : ProjectAddToMessage
{
	public ProjectAddToForTemplateMessage(ProjectDataSet projectDataSet, Guid projectUid, bool deleteOnError, bool allowEntRes, Guid templateUid, string projectName, ProjectDataSet projectDataSetForEvent)
		: base(projectDataSet, projectUid, deleteOnError, allowEntRes, templateUid, projectName, projectDataSetForEvent)
	{
	}
}
