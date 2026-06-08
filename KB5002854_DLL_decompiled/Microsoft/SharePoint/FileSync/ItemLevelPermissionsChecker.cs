using System;

namespace Microsoft.SharePoint.FileSync;

internal class ItemLevelPermissionsChecker : BaseFeatureChecker
{
	public override Exception Exception => new SyncNotConfiguredException(3041, "Sync is not supported when ReadSecurity/WriteSecurity is set to any option other than read/write all items.");

	public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
	{
		if (list.ReadSecurity == 1)
		{
			return list.WriteSecurity != 1;
		}
		return true;
	}
}
