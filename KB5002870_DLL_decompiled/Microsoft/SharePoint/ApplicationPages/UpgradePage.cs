using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class UpgradePage : GlobalAdminPageBase
{
	protected SPManager UpgradeManager => SPManager.Instance;
}
