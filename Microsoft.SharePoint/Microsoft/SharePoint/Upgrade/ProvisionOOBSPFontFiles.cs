using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003241 RID: 12865
	[TargetSchemaVersion("15.0.25.0")]
	internal class ProvisionOOBSPFontFiles : SPSiteWssAction
	{
		// Token: 0x17009DCC RID: 40396
		// (get) Token: 0x0601E8DD RID: 125149 RVA: 0x00A85B29 File Offset: 0x00A83D29
		public override string Description
		{
			get
			{
				return "Provision OOB SPFont files.";
			}
		}

		// Token: 0x0601E8DE RID: 125150 RVA: 0x00A85B30 File Offset: 0x00A83D30
		public override void Upgrade()
		{
			try
			{
				base.Log.InfoTag(2458566U, "Provisioning SharePointPersonality.spfont file in site: {0}\r\nSite Url: {1}", new object[]
				{
					base.Site.RootWeb.Name,
					base.Site.Url
				});
				SPUtility.ProvisionFileInThemeGallery(base.Site, "SharePointPersonality.spfont", "Lists\\themes", "15", "SharePointPersonality font scheme");
				base.Log.InfoTag(2458567U, "Provisioning fontscheme001.spfont file in site: {0}\r\nSite Url: {1}", new object[]
				{
					base.Site.RootWeb.Name,
					base.Site.Url
				});
				SPUtility.ProvisionFileInThemeGallery(base.Site, "fontscheme001.spfont", "Lists\\themes", "15", "fontscheme001");
				base.Log.InfoTag(2458568U, "Provisioning fontscheme002.spfont file in site: {0}\r\nSite Url: {1}", new object[]
				{
					base.Site.RootWeb.Name,
					base.Site.Url
				});
				SPUtility.ProvisionFileInThemeGallery(base.Site, "fontscheme002.spfont", "Lists\\themes", "15", "fontscheme002");
				base.Log.InfoTag(2458569U, "Provisioning fontscheme003.spfont file in site: {0}\r\nSite Url: {1}", new object[]
				{
					base.Site.RootWeb.Name,
					base.Site.Url
				});
				SPUtility.ProvisionFileInThemeGallery(base.Site, "fontscheme003.spfont", "Lists\\themes", "15", "fontscheme003");
			}
			catch (Exception ex)
			{
				base.Log.WarningTag(2458570U, "Error while provisioning OOB SPFont files.", ex);
			}
		}
	}
}
