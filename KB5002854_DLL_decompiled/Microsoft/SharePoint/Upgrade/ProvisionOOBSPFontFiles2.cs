using System;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.34.0")]
internal class ProvisionOOBSPFontFiles2 : SPSiteWssAction
{
	public override string Description => "Provision Additional OOB SPFont files.";

	public override void Upgrade()
	{
		try
		{
			SPList catalog = base.Site.GetCatalog(SPListTemplateType.ThemeCatalog);
			if (catalog != null)
			{
				base.Log.InfoTag(2483910u, "Provisioning fontscheme004.spfont file in site: {0}\r\nSite Url: {1}", base.Site.RootWeb.Name, base.Site.Url);
				SPUtility.ProvisionFileInThemeGallery(base.Site, catalog, "fontscheme004.spfont", "Lists\\themes", "15", "fontscheme004");
				base.Log.InfoTag(2483911u, "Provisioning fontscheme005.spfont file in site: {0}\r\nSite Url: {1}", base.Site.RootWeb.Name, base.Site.Url);
				SPUtility.ProvisionFileInThemeGallery(base.Site, catalog, "fontscheme005.spfont", "Lists\\themes", "15", "fontscheme005");
				base.Log.InfoTag(2483912u, "Provisioning fontscheme006.spfont file in site: {0}\r\nSite Url: {1}", base.Site.RootWeb.Name, base.Site.Url);
				SPUtility.ProvisionFileInThemeGallery(base.Site, catalog, "fontscheme006.spfont", "Lists\\themes", "15", "fontscheme006");
				base.Log.InfoTag(2483913u, "Provisioning fontscheme007.spfont file in site: {0}\r\nSite Url: {1}", base.Site.RootWeb.Name, base.Site.Url);
				SPUtility.ProvisionFileInThemeGallery(base.Site, catalog, "fontscheme007.spfont", "Lists\\themes", "15", "fontscheme007");
			}
			else
			{
				base.Log.WarningTag(2483914u, "Additional OOB SPFont files failed to provision: could not find theme gallery.");
			}
		}
		catch (Exception exception)
		{
			base.Log.WarningTag(2483915u, "Error while provisioning additional OOB SPFont files.", exception);
		}
	}
}
