using System;

namespace Microsoft.SharePoint.FileSync;

internal class IrmChecker : BaseFeatureChecker
{
	public override Exception Exception => new SyncNotConfiguredException(3018, "Sync on IRM library is not implemented.");

	public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
	{
		if (list.IrmEnabled)
		{
			return SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(list.ParentWeb);
		}
		return false;
	}
}
