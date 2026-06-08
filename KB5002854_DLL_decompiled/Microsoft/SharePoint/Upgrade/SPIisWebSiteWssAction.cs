using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPIisWebSiteWssAction : SPAction
{
	protected SPIisWebSite IisWebSite => base.UpgradableObject as SPIisWebSite;

	protected SPWebApplication WebApplication => (base.SPSequence as SPIisWebSiteSequence).WebApplication;

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
