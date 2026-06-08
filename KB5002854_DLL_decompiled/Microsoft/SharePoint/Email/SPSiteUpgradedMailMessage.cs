namespace Microsoft.SharePoint.Email;

internal class SPSiteUpgradedMailMessage : SPSiteUpgradeMailMessageBase
{
	public SPSiteUpgradedMailMessage(SPSite site)
		: base(site)
	{
		base.TemplateName = "SiteUpgraded";
	}
}
