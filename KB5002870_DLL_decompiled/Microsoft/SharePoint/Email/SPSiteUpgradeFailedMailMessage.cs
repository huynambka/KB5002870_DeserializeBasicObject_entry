namespace Microsoft.SharePoint.Email;

internal class SPSiteUpgradeFailedMailMessage : SPSiteUpgradeMailMessageBase
{
	public SPSiteUpgradeFailedMailMessage(SPSite site)
		: base(site)
	{
		base.TemplateName = "SiteUpgradeFailed";
	}
}
