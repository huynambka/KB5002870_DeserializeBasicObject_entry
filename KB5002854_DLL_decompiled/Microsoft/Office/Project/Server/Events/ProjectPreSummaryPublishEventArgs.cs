using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectPreSummaryPublishEventArgs : PreEventArgs
{
	private string _projectName;

	private Guid _projectGuid;

	private Guid _jobGuid;

	public string ProjectName => _projectName;

	public Guid ProjectGuid => _projectGuid;

	public Guid JobGuid => _jobGuid;

	protected ProjectPreSummaryPublishEventArgs()
	{
	}

	public ProjectPreSummaryPublishEventArgs(string projectName, Guid projectGuid, Guid jobGuid)
	{
		_projectName = projectName;
		_projectGuid = projectGuid;
		_jobGuid = jobGuid;
	}
}
