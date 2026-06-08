using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CAA RID: 7338
	internal class SPCorporateCuratedGalleryManager : SPCorporateCuratedGalleryManagerBase
	{
		// Token: 0x17005861 RID: 22625
		// (get) Token: 0x060122D2 RID: 74450 RVA: 0x006FD770 File Offset: 0x006FB970
		private string WebApplicationName
		{
			get
			{
				return this.webApplication.Name;
			}
		}

		// Token: 0x060122D3 RID: 74451 RVA: 0x006FD77D File Offset: 0x006FB97D
		internal SPCorporateCuratedGalleryManager(SPWebApplication webApp)
			: base(true)
		{
			if (webApp == null)
			{
				throw new ArgumentNullException("webApp");
			}
			this.webApplication = webApp;
			base.Settings = new SPCorporateCuratedGallerySettings(webApp, true);
		}

		// Token: 0x060122D4 RID: 74452 RVA: 0x006FD7B0 File Offset: 0x006FB9B0
		internal Guid CreateHostSite(string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, bool overwrite)
		{
			string text = SPCorporateCuratedGalleryHelper.GenerateHostSiteUrl(this.webApplication);
			return base.CreateHostSite(text, ownerLogin, ownerName, ownerEmail, contactLogin, contactName, contactEmail, lcid, overwrite);
		}

		// Token: 0x060122D5 RID: 74453 RVA: 0x006FD7E0 File Offset: 0x006FB9E0
		internal override Guid CreateHostSite(string siteUrl, string title, string description, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, SPQuota quota, bool overwrite)
		{
			this.EnsureSettingsFeature();
			if (base.HostSiteUrl != null && !overwrite)
			{
				ULS.SendTraceTag(407685U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "A Corporate Curated Gallery site already exists for web application {0}.", new object[] { this.WebApplicationName });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteAlreadyExists", new object[] { base.HostSiteUrl }));
			}
			ULS.SendTraceTag(1843675U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Creating Corporate Callery site on web application {0} with URL {1}.", new object[] { this.WebApplicationName, siteUrl });
			Guid id;
			using (SPSite spsite = this.webApplication.Sites.Add(siteUrl, title, description, lcid, "APPCATALOG#0", ownerLogin, ownerName, ownerEmail, contactLogin, contactName, contactEmail))
			{
				if (spsite == null)
				{
					ULS.SendTraceTag(407687U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "A Corporate Curated Gallery site was not created successfully on web application {0}.", new object[] { this.webApplication.GetResponseUri(SPUrlZone.Default) });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteCreationFailedSilently", new object[0]));
				}
				using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(spsite.ID))
				{
					if (quota != null)
					{
						spsiteAdministration.Quota = quota;
					}
					base.Settings.UpdateSettings(spsiteAdministration.Site, true);
				}
				ULS.SendTraceTag(407686U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A Corporate Curated Gallery site was created successfully on web application {0}.", new object[] { this.WebApplicationName });
				id = spsite.ID;
			}
			return id;
		}

		// Token: 0x060122D6 RID: 74454 RVA: 0x006FD98C File Offset: 0x006FBB8C
		private void EnsureSettingsFeature()
		{
			SPCorporateCuratedGalleryHelper.EnsureSettingsFeature(this.webApplication);
		}

		// Token: 0x0400BD18 RID: 48408
		private SPWebApplication webApplication;
	}
}
