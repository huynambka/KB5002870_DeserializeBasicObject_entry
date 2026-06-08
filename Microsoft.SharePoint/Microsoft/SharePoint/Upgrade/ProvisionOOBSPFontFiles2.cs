using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200324A RID: 12874
	[TargetSchemaVersion("15.0.34.0")]
	internal class ProvisionOOBSPFontFiles2 : SPSiteWssAction
	{
		// Token: 0x17009DD5 RID: 40405
		// (get) Token: 0x0601E8F9 RID: 125177 RVA: 0x00A86254 File Offset: 0x00A84454
		public override string Description
		{
			get
			{
				return "Provision Additional OOB SPFont files.";
			}
		}

		// Token: 0x0601E8FA RID: 125178 RVA: 0x00A8625C File Offset: 0x00A8445C
		public override void Upgrade()
		{
			try
			{
				SPList catalog = base.Site.GetCatalog(SPListTemplateType.ThemeCatalog);
				if (catalog != null)
				{
					base.Log.InfoTag(2483910U, "Provisioning fontscheme004.spfont file in site: {0}\r\nSite Url: {1}", new object[]
					{
						base.Site.RootWeb.Name,
						base.Site.Url
					});
					SPUtility.ProvisionFileInThemeGallery(base.Site, catalog, "fontscheme004.spfont", "Lists\\themes", "15", "fontscheme004");
					base.Log.InfoTag(2483911U, "Provisioning fontscheme005.spfont file in site: {0}\r\nSite Url: {1}", new object[]
					{
						base.Site.RootWeb.Name,
						base.Site.Url
					});
					SPUtility.ProvisionFileInThemeGallery(base.Site, catalog, "fontscheme005.spfont", "Lists\\themes", "15", "fontscheme005");
					base.Log.InfoTag(2483912U, "Provisioning fontscheme006.spfont file in site: {0}\r\nSite Url: {1}", new object[]
					{
						base.Site.RootWeb.Name,
						base.Site.Url
					});
					SPUtility.ProvisionFileInThemeGallery(base.Site, catalog, "fontscheme006.spfont", "Lists\\themes", "15", "fontscheme006");
					base.Log.InfoTag(2483913U, "Provisioning fontscheme007.spfont file in site: {0}\r\nSite Url: {1}", new object[]
					{
						base.Site.RootWeb.Name,
						base.Site.Url
					});
					SPUtility.ProvisionFileInThemeGallery(base.Site, catalog, "fontscheme007.spfont", "Lists\\themes", "15", "fontscheme007");
				}
				else
				{
					base.Log.WarningTag(2483914U, "Additional OOB SPFont files failed to provision: could not find theme gallery.");
				}
			}
			catch (Exception ex)
			{
				base.Log.WarningTag(2483915U, "Error while provisioning additional OOB SPFont files.", ex);
			}
		}
	}
}
