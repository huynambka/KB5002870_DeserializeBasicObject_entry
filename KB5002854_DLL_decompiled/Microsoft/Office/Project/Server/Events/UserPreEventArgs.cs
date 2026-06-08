using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UserPreEventArgs : PreEventArgs
{
	private Guid _resUid;

	private string _resName;

	public Guid ResUid => _resUid;

	public string ResName => _resName;

	protected UserPreEventArgs()
	{
	}

	public UserPreEventArgs(Guid resUid, string resName)
	{
		_resUid = resUid;
		_resName = resName;
	}
}
