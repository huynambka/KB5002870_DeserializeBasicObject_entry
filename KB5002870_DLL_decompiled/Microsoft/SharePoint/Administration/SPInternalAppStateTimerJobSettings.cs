using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("A9A78582-47ED-4565-A95B-80AB3BE7A08D")]
[Serializable]
internal class SPInternalAppStateTimerJobSettings : SPPersistedObject
{
	[Persisted]
	private int appStateTimeInterval;

	public int AppStateTimeInterval
	{
		get
		{
			return appStateTimeInterval;
		}
		set
		{
			appStateTimeInterval = value;
		}
	}

	public SPInternalAppStateTimerJobSettings()
	{
	}

	public SPInternalAppStateTimerJobSettings(SPService parent, int appStateTimeInterval)
		: base("SPInternalAppStateTimerJobSettings" + parent.Id, parent)
	{
		this.appStateTimeInterval = appStateTimeInterval;
	}
}
