using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPTimerServiceDatabaseAction : SPDatabaseWssAction
{
	protected SPTimerServiceDatabase TimerServiceDatabase => base.UpgradableObject as SPTimerServiceDatabase;
}
