using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class WssWorkspaceAddressDeletingEventArgs : PreEventArgs
{
	private Guid _projectUid;

	public Guid ProjectUid => _projectUid;

	protected WssWorkspaceAddressDeletingEventArgs()
	{
	}

	public WssWorkspaceAddressDeletingEventArgs(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}
