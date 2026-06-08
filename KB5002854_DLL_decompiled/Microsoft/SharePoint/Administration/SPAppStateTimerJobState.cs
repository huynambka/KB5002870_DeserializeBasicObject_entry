using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("AF6026AC-890E-4CA4-8453-48EB6283D2C9")]
[Serializable]
internal class SPAppStateTimerJobState : SPPersistedObject
{
	[Persisted]
	private DateTime lastAppStateSyncTime;

	[Persisted]
	private DateTime lastFastAppRevokeSyncTime;

	[Persisted]
	private List<string> revokedAssets;

	[Persisted]
	private List<Guid> revokedClientIds;

	[Persisted]
	private int numberOfSubsequentFastRevocationFailures;

	[Persisted]
	private int numberOfSubsequentAppStateSyncFailures;

	internal List<Guid> RevokedClientIds
	{
		get
		{
			return revokedClientIds;
		}
		set
		{
			revokedClientIds = value;
		}
	}

	internal List<string> RevokedAssets
	{
		get
		{
			return revokedAssets;
		}
		set
		{
			revokedAssets = value;
		}
	}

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

	internal DateTime LastFastAppRevokeSyncTime
	{
		get
		{
			return lastFastAppRevokeSyncTime;
		}
		set
		{
			lastFastAppRevokeSyncTime = value;
		}
	}

	internal int NumberOfSubsequentFastRevocationFailures
	{
		get
		{
			return numberOfSubsequentFastRevocationFailures;
		}
		set
		{
			numberOfSubsequentFastRevocationFailures = value;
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

	public SPAppStateTimerJobState()
	{
	}

	public SPAppStateTimerJobState(SPService parent)
		: base("SPAppStateTimerJobState" + parent.Id, parent)
	{
		revokedClientIds = new List<Guid>();
		lastAppStateSyncTime = new DateTime(0L);
		lastFastAppRevokeSyncTime = new DateTime(0L);
		numberOfSubsequentFastRevocationFailures = 0;
	}
}
