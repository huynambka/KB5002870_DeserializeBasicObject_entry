using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class AdSyncGroupSynchronizingEventArgs : PreEventArgs
{
	private Guid _PWAGroupGuid;

	private string _PWAGroupName;

	private Guid _ADGroupGuid;

	private string _ADGroupName;

	public Guid PWAGroupGuid => _PWAGroupGuid;

	public string PWAGroupName => _PWAGroupName;

	public Guid ADGroupGuid => _ADGroupGuid;

	public string ADGroupName => _ADGroupName;

	protected AdSyncGroupSynchronizingEventArgs()
	{
	}

	public AdSyncGroupSynchronizingEventArgs(Guid PWAGroupGuid, string PWAGroupName, Guid ADGroupGuid, string ADGroupName)
	{
		_PWAGroupGuid = PWAGroupGuid;
		_PWAGroupName = PWAGroupName;
		_ADGroupGuid = ADGroupGuid;
		_ADGroupName = ADGroupName;
	}
}
