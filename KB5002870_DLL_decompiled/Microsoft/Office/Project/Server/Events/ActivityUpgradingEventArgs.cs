using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ActivityUpgradingEventArgs : PreEventArgs
{
	private Guid _projectUid;

	public Guid ProjectUid => _projectUid;

	protected ActivityUpgradingEventArgs()
	{
	}

	public ActivityUpgradingEventArgs(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}
