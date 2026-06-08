using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPContentDatabaseAction2 : SPDatabaseWssAction
{
	public SPContentDatabase ContentDatabase => base.UpgradableObject as SPContentDatabase;

	public SPWebApplication WebApplication
	{
		get
		{
			SPContentDatabase sPContentDatabase = base.UpgradableObject as SPContentDatabase;
			if (sPContentDatabase.WebApplication != null)
			{
				return sPContentDatabase.WebApplication;
			}
			return sPContentDatabase.UpgradeContext[typeof(SPWebApplication)] as SPWebApplication;
		}
	}
}
