using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

internal abstract class SecureStoreServiceApplicationAction : SPAction
{
	protected SecureStoreServiceApplication SecureStoreServiceApplication => ((SPAction)this).UpgradableObject as SecureStoreServiceApplication;

	public override void Rollback()
	{
	}

	public override void Commit()
	{
	}
}
