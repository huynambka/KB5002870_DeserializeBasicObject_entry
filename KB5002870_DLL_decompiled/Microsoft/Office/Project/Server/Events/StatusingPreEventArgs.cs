using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusingPreEventArgs : PreEventArgs
{
	private Guid _projectID;

	private Guid _assignmentID;

	public Guid ProjectID => _projectID;

	public Guid AssignmentID => _assignmentID;

	public StatusingPreEventArgs()
	{
		_projectID = Guid.Empty;
		_assignmentID = Guid.Empty;
	}

	public StatusingPreEventArgs(Guid projectID, Guid assignmentID)
	{
		_projectID = projectID;
		_assignmentID = assignmentID;
	}
}
