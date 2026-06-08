using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusingPostEventArgs : PostEventArgs
{
	private Guid _projectID;

	private Guid _assignmentID;

	public Guid ProjectID => _projectID;

	public Guid AssignmentID => _assignmentID;

	public StatusingPostEventArgs()
	{
		_projectID = Guid.Empty;
		_assignmentID = Guid.Empty;
	}

	public StatusingPostEventArgs(Guid projectID, Guid assignmentID)
	{
		_projectID = projectID;
		_assignmentID = assignmentID;
	}
}
