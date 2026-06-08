using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class WssWorkspaceAddressDeletedEventArgs : PostEventArgs
{
	private Guid _projectUid;

	public Guid ProjectUid => _projectUid;

	protected WssWorkspaceAddressDeletedEventArgs()
	{
	}

	public WssWorkspaceAddressDeletedEventArgs(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}
