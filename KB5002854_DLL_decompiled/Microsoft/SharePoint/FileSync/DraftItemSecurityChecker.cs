using System;

namespace Microsoft.SharePoint.FileSync;

internal class DraftItemSecurityChecker : BaseFeatureChecker
{
	public override Exception Exception => new SyncNotConfiguredException(3040, "Sync is not supported when Minor versions are enabled and Draft Item Security is set to other than 'Any user who can read items'");

	public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
	{
		if (list.EnableMinorVersions)
		{
			return list.DraftVersionVisibility != DraftVisibilityType.Reader;
		}
		return false;
	}
}
