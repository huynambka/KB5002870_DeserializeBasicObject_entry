using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPTenantCorporateCuratedGalleryManager : SPCorporateCuratedGalleryManagerBase
{
	private SPSite tenantAdminSite;

	private string tenantName;

	private string TenantName
	{
		get
		{
			if (tenantName == null)
			{
				tenantName = tenantAdminSite.SiteSubscription.ToString();
			}
			return tenantName;
		}
	}

	internal SPTenantCorporateCuratedGalleryManager(SPSite tenantAdminSite)
		: base(useSiteAdministration: false)
	{
		if (tenantAdminSite == null)
		{
			throw new ArgumentNullException("tenantAdminSite");
		}
		if (tenantAdminSite.AdministrationSiteType != SPAdministrationSiteType.TenantAdministration)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_SiteMustBeTenantAdmin", "tenantAdminSite"));
		}
		this.tenantAdminSite = tenantAdminSite;
		base.Settings = new SPTenantCorporateCuratedGallerySettings(tenantAdminSite);
		if (!base.Settings.PrerequisitesSatisfied)
		{
			ULS.SendTraceTag(407691u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Site Subscription Settings Service is not running.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SiteSubscriptionSettingsUnavailable"));
		}
	}

	internal Guid CreateHostSite(string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, bool overwrite)
	{
		string additionalNodes = SPCorporateCuratedGalleryHelper.GenerateHostSiteUrl(tenantAdminSite.WebApplication);
		Uri uri = SPAlternateUrl.Canonicalize(new Uri(tenantAdminSite.Url));
		additionalNodes = SPUrlUtility.CombineUrl(uri.ToString(), additionalNodes);
		return CreateHostSite(additionalNodes, ownerLogin, ownerName, ownerEmail, contactLogin, contactName, contactEmail, lcid, overwrite);
	}

	internal override Guid CreateHostSite(string siteUrl, string siteTitle, string siteDescription, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, SPQuota quota, bool overwrite)
	{
		if (base.HostSiteUrl != null && !overwrite)
		{
			ULS.SendTraceTag(407692u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "A Corporate Curated Gallery site already exists for the tenant {0}.", TenantName);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteAlreadyExists", base.Settings.HostSiteUrl));
		}
		if (!tenantAdminSite.WebApplication.SelfServiceSiteCreationEnabled)
		{
			ULS.SendTraceTag(1099740u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot create Corporate Curated Gallery site since Self-Service Site Creation is not enabled.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_SettingsOrServicesNotAvailable"));
		}
		ULS.SendTraceTag(1843678u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Creating a Corporate Curated Gallery site for the tenant {0} with URL {1}.", TenantName, siteUrl);
		using SPSite sPSite = tenantAdminSite.SelfServiceCreateSite(siteUrl, siteTitle, siteDescription, lcid, "APPCATALOG#0", ownerLogin, ownerName, ownerEmail, contactLogin, contactName, contactEmail, null, tenantAdminSite.SiteSubscription);
		base.Settings.UpdateSettings(sPSite, checkWebTemplate: true);
		ULS.SendTraceTag(407693u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A Corporate Curated Gallery site was created successfully for the tenant {0}.", TenantName);
		return sPSite.ID;
	}
}
