namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPSiteWssAction : SPAction
{
	protected SPSite Site => base.UpgradableObject as SPSite;

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
