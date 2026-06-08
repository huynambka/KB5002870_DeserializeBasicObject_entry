using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class SyncInfo
{
	public byte[] PreviousSyncCookie { get; set; }

	public byte[] CurrentSyncCookie { get; set; }

	public PolicyVersion LatestVersion { get; set; }

	public SyncInfo()
	{
	}

	public SyncInfo(byte[] previousSyncCookie, byte[] currentSyncCookie, PolicyVersion latestVersion)
	{
		PreviousSyncCookie = previousSyncCookie;
		CurrentSyncCookie = currentSyncCookie;
		LatestVersion = latestVersion;
	}
}
