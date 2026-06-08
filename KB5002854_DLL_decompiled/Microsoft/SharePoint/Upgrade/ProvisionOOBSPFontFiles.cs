using System;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.25.0")]
internal class ProvisionOOBSPFontFiles : SPSiteWssAction
{
	public override string Description => "Provision OOB SPFont files.";

	public override void Upgrade()
	{
		try
		{
			base.Log.InfoTag(2458566u, "Provisioning SharePointPersonality.spfont file in site: {0}\r\nSite Url: {1}", base.Site.RootWeb.Name, base.Site.Url);
			SPUtility.ProvisionFileInThemeGallery(base.Site, "SharePointPersonality.spfont", "Lists\\themes", "15", "SharePointPersonality font scheme");
			base.Log.InfoTag(2458567u, "Provisioning fontscheme001.spfont file in site: {0}\r\nSite Url: {1}", base.Site.RootWeb.Name, base.Site.Url);
			SPUtility.ProvisionFileInThemeGallery(base.Site, "fontscheme001.spfont", "Lists\\themes", "15", "fontscheme001");
			base.Log.InfoTag(2458568u, "Provisioning fontscheme002.spfont file in site: {0}\r\nSite Url: {1}", base.Site.RootWeb.Name, base.Site.Url);
			SPUtility.ProvisionFileInThemeGallery(base.Site, "fontscheme002.spfont", "Lists\\themes", "15", "fontscheme002");
			base.Log.InfoTag(2458569u, "Provisioning fontscheme003.spfont file in site: {0}\r\nSite Url: {1}", base.Site.RootWeb.Name, base.Site.Url);
			SPUtility.ProvisionFileInThemeGallery(base.Site, "fontscheme003.spfont", "Lists\\themes", "15", "fontscheme003");
		}
		catch (Exception exception)
		{
			base.Log.WarningTag(2458570u, "Error while provisioning OOB SPFont files.", exception);
		}
	}
}
