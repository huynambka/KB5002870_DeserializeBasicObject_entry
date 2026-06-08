using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectPostSummaryPublishEventArgs : PostEventArgs
{
	private string _projectName;

	private Guid _projectGuid;

	private Guid _jobGuid;

	public string ProjectName => _projectName;

	public Guid ProjectGuid => _projectGuid;

	public Guid JobGuid => _jobGuid;

	protected ProjectPostSummaryPublishEventArgs()
	{
	}

	public ProjectPostSummaryPublishEventArgs(string projectName, Guid projectGuid, Guid jobGuid)
	{
		_projectName = projectName;
		_projectGuid = projectGuid;
		_jobGuid = jobGuid;
	}
}
