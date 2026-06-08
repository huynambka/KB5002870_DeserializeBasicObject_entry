namespace Microsoft.SharePoint.Email;

internal class SPUpgradeAvailableMailMessage : SPSiteUpgradeMailMessageBase
{
	public SPUpgradeAvailableMailMessage(SPSite site)
		: base(site)
	{
		base.TemplateName = "UpgradeAvailable";
	}
}
