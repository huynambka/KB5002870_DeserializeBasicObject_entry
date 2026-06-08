using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectAddToMessage
{
	public ProjectDataSet ProjectDataSet { get; private set; }

	public ProjectDataSet ProjectDataSetForEvent { get; private set; }

	public Guid ProjectUid { get; private set; }

	public bool DeleteOnError { get; private set; }

	public bool AllowEnterpriseResources { get; private set; }

	public Guid TemplateUid { get; private set; }

	public string ProjectName { get; private set; }

	public ProjectAddToMessage(ProjectDataSet projectDataSet, Guid projectUid, bool deleteOnError, bool allowEntRes, Guid templateUid, string projectName, ProjectDataSet projectDataSetForEvent)
	{
		ProjectDataSet = projectDataSet;
		ProjectUid = projectUid;
		DeleteOnError = deleteOnError;
		AllowEnterpriseResources = allowEntRes;
		TemplateUid = templateUid;
		ProjectName = projectName;
		ProjectDataSetForEvent = projectDataSetForEvent;
	}
}
