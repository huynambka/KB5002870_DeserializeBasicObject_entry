using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectImportTaskListMessage
{
	private readonly Guid projectUID;

	private readonly TaskListImportInfo info;

	public Guid WebUniqueId => info.WebUniqueId;

	public Guid ListUniqueId => info.ListUniqueId;

	public Guid ProjectUniqueId => projectUID;

	public string ProjectName => info.ProjectName;

	public ProjectImportTaskListMessage(Guid projectUID, TaskListImportInfo info)
	{
		this.projectUID = projectUID;
		this.info = info;
	}
}
