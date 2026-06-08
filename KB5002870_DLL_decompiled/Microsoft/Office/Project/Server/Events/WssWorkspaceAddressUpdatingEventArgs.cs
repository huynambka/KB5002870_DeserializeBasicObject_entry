using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class WssWorkspaceAddressUpdatingEventArgs : PreEventArgs
{
	private Guid _projectUid;

	private string _newWebName;

	private Guid _newWSSServerUID;

	public Guid ProjectUid => _projectUid;

	public string NewWebName => _newWebName;

	public Guid NewWSSServerUID => _newWSSServerUID;

	protected WssWorkspaceAddressUpdatingEventArgs()
	{
	}

	public WssWorkspaceAddressUpdatingEventArgs(Guid projectUid, string newWebName, Guid newWSSServerUID)
	{
		_projectUid = projectUid;
		_newWebName = newWebName;
		_newWSSServerUID = newWSSServerUID;
	}
}
