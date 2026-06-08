using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UpdatedScheduledProjectEventArgs : PostEventArgs
{
	private Guid _projectUid;

	public Guid ProjectUid => _projectUid;

	protected UpdatedScheduledProjectEventArgs()
	{
	}

	public UpdatedScheduledProjectEventArgs(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}
