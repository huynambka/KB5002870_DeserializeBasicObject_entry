using System;

namespace Microsoft.SharePoint.FileSync;

internal class ExcludeFromOfflineClientChecker : BaseFeatureChecker
{
	public override Exception Exception => new SyncNotConfiguredException(3030, "Sync is not supported when ExcludeFromOfflineClient is set.");

	public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
	{
		if (!list.EffectiveExcludeFromOfflineClient)
		{
			return list.ParentWeb.EffectiveExcludeFromOfflineClient;
		}
		return true;
	}
}
