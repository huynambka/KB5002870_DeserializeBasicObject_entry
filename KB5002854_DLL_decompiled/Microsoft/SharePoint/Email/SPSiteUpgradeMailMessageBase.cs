using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email;

internal class SPSiteUpgradeMailMessageBase : SPMailMessage
{
	protected SPSiteUpgradeMailMessageBase(SPSite site)
		: base(site.RootWeb)
	{
		base.Context["siteurl"] = site.Url;
		base.Context["sitehealthcheckurl"] = SPUtility.GetWebLayoutsFolder(site.RootWeb) + "sitehealthcheck.aspx";
		base.Context["siteupgradeurl"] = SPUtility.GetWebLayoutsFolder(site.RootWeb) + "siteupgrade.aspx";
		base.Context["sitewhatsnewurl"] = SPUtility.GetWebLayoutsFolder(site.RootWeb) + "siteupgrade.aspx";
	}
}
