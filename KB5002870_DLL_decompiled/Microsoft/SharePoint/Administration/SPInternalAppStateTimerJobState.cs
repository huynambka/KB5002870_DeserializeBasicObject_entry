using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("3DFF317A-1DD9-4971-A9EE-AC7603BC71C5")]
[Serializable]
internal class SPInternalAppStateTimerJobState : SPPersistedObject
{
	[Persisted]
	private DateTime lastAppStateSyncTime;

	[Persisted]
	private int numberOfSubsequentAppStateSyncFailures;

	internal DateTime LastAppStateSyncTime
	{
		get
		{
			return lastAppStateSyncTime;
		}
		set
		{
			lastAppStateSyncTime = value;
		}
	}

	internal int NumberOfSubsequentAppStateSyncFailures
	{
		get
		{
			return numberOfSubsequentAppStateSyncFailures;
		}
		set
		{
			numberOfSubsequentAppStateSyncFailures = value;
		}
	}

	public SPInternalAppStateTimerJobState()
	{
	}

	public SPInternalAppStateTimerJobState(SPService parent)
		: base("SPInternalAppStateTimerJobState" + parent.Id, parent)
	{
		lastAppStateSyncTime = new DateTime(0L);
		numberOfSubsequentAppStateSyncFailures = 0;
	}
}
