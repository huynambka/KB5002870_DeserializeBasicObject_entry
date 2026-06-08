using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusingPreApplyEventArgs : PreEventArgs
{
	private Guid _projectID;

	private Guid[] _acceptedAssignments;

	private Guid[] _rejectedAssignments;

	public Guid ProjectID => _projectID;

	public Guid[] AcceptedAssignments => _acceptedAssignments;

	public Guid[] RejectedAssignments => _rejectedAssignments;

	protected StatusingPreApplyEventArgs()
	{
	}

	public StatusingPreApplyEventArgs(Guid projectID, Guid[] acceptedAssignments, Guid[] rejectedAssignments)
	{
		_projectID = projectID;
		_acceptedAssignments = acceptedAssignments;
		_rejectedAssignments = rejectedAssignments;
	}
}
