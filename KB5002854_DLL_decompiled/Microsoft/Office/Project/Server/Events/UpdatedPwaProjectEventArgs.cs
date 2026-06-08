using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UpdatedPwaProjectEventArgs : PostEventArgs
{
	private Guid _projectUid;

	public Guid ProjectUid => _projectUid;

	protected UpdatedPwaProjectEventArgs()
	{
	}

	public UpdatedPwaProjectEventArgs(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}
