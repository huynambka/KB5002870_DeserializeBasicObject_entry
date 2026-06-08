using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class AdSyncERPSynchronizingEventArgs : PreEventArgs
{
	private Guid _ADGroupGuid;

	private string _ADGroupName;

	public Guid ADGroupGuid => _ADGroupGuid;

	public string ADGroupName => _ADGroupName;

	protected AdSyncERPSynchronizingEventArgs()
	{
	}

	public AdSyncERPSynchronizingEventArgs(Guid ADGroupGuid, string ADGroupName)
	{
		_ADGroupGuid = ADGroupGuid;
		_ADGroupName = ADGroupName;
	}
}
