using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CBA RID: 7354
	internal class SPTenantCorporateCuratedGalleryManager : SPCorporateCuratedGalleryManagerBase
	{
		// Token: 0x1700588A RID: 22666
		// (get) Token: 0x0601237C RID: 74620 RVA: 0x00700CBD File Offset: 0x006FEEBD
		private string TenantName
		{
			get
			{
				if (this.tenantName == null)
				{
					this.tenantName = this.tenantAdminSite.SiteSubscription.ToString();
				}
				return this.tenantName;
			}
		}

		// Token: 0x0601237D RID: 74621 RVA: 0x00700CE4 File Offset: 0x006FEEE4
		internal SPTenantCorporateCuratedGalleryManager(SPSite tenantAdminSite)
			: base(false)
		{
			if (tenantAdminSite == null)
			{
				throw new ArgumentNullException("tenantAdminSite");
			}
			if (tenantAdminSite.AdministrationSiteType != SPAdministrationSiteType.TenantAdministration)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_SiteMustBeTenantAdmin", new object[] { "tenantAdminSite" }));
			}
			this.tenantAdminSite = tenantAdminSite;
			base.Settings = new SPTenantCorporateCuratedGallerySettings(tenantAdminSite);
			if (!base.Settings.PrerequisitesSatisfied)
			{
				ULS.SendTraceTag(407691U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Site Subscription Settings Service is not running.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SiteSubscriptionSettingsUnavailable", new object[0]));
			}
		}

		// Token: 0x0601237E RID: 74622 RVA: 0x00700D88 File Offset: 0x006FEF88
		internal Guid CreateHostSite(string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, bool overwrite)
		{
			string text = SPCorporateCuratedGalleryHelper.GenerateHostSiteUrl(this.tenantAdminSite.WebApplication);
			Uri uri = SPAlternateUrl.Canonicalize(new Uri(this.tenantAdminSite.Url));
			text = SPUrlUtility.CombineUrl(uri.ToString(), text);
			return base.CreateHostSite(text, ownerLogin, ownerName, ownerEmail, contactLogin, contactName, contactEmail, lcid, overwrite);
		}

		// Token: 0x0601237F RID: 74623 RVA: 0x00700DE0 File Offset: 0x006FEFE0
		internal override Guid CreateHostSite(string siteUrl, string siteTitle, string siteDescription, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, SPQuota quota, bool overwrite)
		{
			if (base.HostSiteUrl != null && !overwrite)
			{
				ULS.SendTraceTag(407692U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "A Corporate Curated Gallery site already exists for the tenant {0}.", new object[] { this.TenantName });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteAlreadyExists", new object[] { base.Settings.HostSiteUrl }));
			}
			if (!this.tenantAdminSite.WebApplication.SelfServiceSiteCreationEnabled)
			{
				ULS.SendTraceTag(1099740U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot create Corporate Curated Gallery site since Self-Service Site Creation is not enabled.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_SettingsOrServicesNotAvailable", new object[0]));
			}
			ULS.SendTraceTag(1843678U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Creating a Corporate Curated Gallery site for the tenant {0} with URL {1}.", new object[] { this.TenantName, siteUrl });
			Guid id;
			using (SPSite spsite = this.tenantAdminSite.SelfServiceCreateSite(siteUrl, siteTitle, siteDescription, lcid, "APPCATALOG#0", ownerLogin, ownerName, ownerEmail, contactLogin, contactName, contactEmail, null, this.tenantAdminSite.SiteSubscription))
			{
				base.Settings.UpdateSettings(spsite, true);
				ULS.SendTraceTag(407693U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A Corporate Curated Gallery site was created successfully for the tenant {0}.", new object[] { this.TenantName });
				id = spsite.ID;
			}
			return id;
		}

		// Token: 0x0400BD75 RID: 48501
		private SPSite tenantAdminSite;

		// Token: 0x0400BD76 RID: 48502
		private string tenantName;
	}
}
