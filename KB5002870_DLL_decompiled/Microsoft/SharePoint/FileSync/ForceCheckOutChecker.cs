using System;

namespace Microsoft.SharePoint.FileSync;

internal class ForceCheckOutChecker : BaseFeatureChecker
{
	public override Exception Exception => new SyncNotConfiguredException(3020, "Sync on library requiring checkout is not supported.");

	public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
	{
		return list.ForceCheckout;
	}
}
