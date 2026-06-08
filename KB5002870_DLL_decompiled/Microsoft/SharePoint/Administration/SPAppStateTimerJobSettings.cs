using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("992BBC46-9779-4632-AD15-DE9E4B2CF255")]
[Serializable]
internal class SPAppStateTimerJobSettings : SPPersistedObject
{
	[Persisted]
	private bool isDisableListSyncEnabled;

	[Persisted]
	private int appStateTimeInterval;

	[Persisted]
	private int fastRevocationTimeInterval;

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

	public int FastRevocationTimeInterval
	{
		get
		{
			return fastRevocationTimeInterval;
		}
		set
		{
			fastRevocationTimeInterval = value;
		}
	}

	public bool IsDisableListSyncEnabled
	{
		get
		{
			return isDisableListSyncEnabled;
		}
		set
		{
			isDisableListSyncEnabled = value;
		}
	}

	public SPAppStateTimerJobSettings()
	{
	}

	public SPAppStateTimerJobSettings(SPService parent, int appStateTimeInterval, int fastRevokedStateTimeInterval, bool isDisableListSyncEnabled)
		: base("SPAppStateTimerJobSettings" + parent.Id, parent)
	{
		this.appStateTimeInterval = appStateTimeInterval;
		fastRevocationTimeInterval = fastRevokedStateTimeInterval;
		this.isDisableListSyncEnabled = isDisableListSyncEnabled;
	}

	public override void Update()
	{
		base.Update();
	}
}
