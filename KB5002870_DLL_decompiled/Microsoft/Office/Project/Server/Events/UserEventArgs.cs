using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserEventArgs : PostEventArgs
{
	private Guid _resUid;

	private string _resName;

	public Guid ResUid => _resUid;

	public string ResName => _resName;

	protected UserEventArgs()
	{
	}

	public UserEventArgs(Guid resUid, string resName)
	{
		_resUid = resUid;
		_resName = resName;
	}
}
