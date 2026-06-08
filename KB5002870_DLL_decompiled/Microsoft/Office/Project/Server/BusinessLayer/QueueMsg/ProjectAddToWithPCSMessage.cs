using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectAddToWithPCSMessage : ProjectAddToMessage
{
	public Guid SessionUid { get; private set; }

	public ProjectAddToWithPCSMessage(ProjectDataSet projectDataSet, Guid projectUid, Guid sessionUid, bool deleteOnError, bool allowEntRes, Guid templateUid, string projectName, ProjectDataSet projectDataSetForEvent)
		: base(projectDataSet, projectUid, deleteOnError, allowEntRes, templateUid, projectName, projectDataSetForEvent)
	{
		SessionUid = sessionUid;
	}
}
