using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ActivityUpgradedEventArgs : PostEventArgs
{
	private Guid _projectUid;

	public Guid ProjectUid => _projectUid;

	protected ActivityUpgradedEventArgs()
	{
	}

	public ActivityUpgradedEventArgs(Guid projectUid)
	{
		_projectUid = projectUid;
	}
}
