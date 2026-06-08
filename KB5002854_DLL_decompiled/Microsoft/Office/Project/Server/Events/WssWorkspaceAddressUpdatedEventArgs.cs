using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class WssWorkspaceAddressUpdatedEventArgs : PostEventArgs
{
	private Guid _currentWSSServerUID;

	private string _workspaceName;

	private Guid _projectUid;

	public Guid CurrentWSSServerUID => _currentWSSServerUID;

	public string WorkspaceName => _workspaceName;

	public Guid ProjectUid => _projectUid;

	protected WssWorkspaceAddressUpdatedEventArgs()
	{
	}

	public WssWorkspaceAddressUpdatedEventArgs(Guid currentWSSServerUID, string workspaceName, Guid projectUid)
	{
		_currentWSSServerUID = currentWSSServerUID;
		_workspaceName = workspaceName;
		_projectUid = projectUid;
	}
}
