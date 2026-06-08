using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPCorporateCuratedGalleryManager : SPCorporateCuratedGalleryManagerBase
{
	private SPWebApplication webApplication;

	private string WebApplicationName => webApplication.Name;

	internal SPCorporateCuratedGalleryManager(SPWebApplication webApp)
		: base(useSiteAdministration: true)
	{
		if (webApp == null)
		{
			throw new ArgumentNullException("webApp");
		}
		webApplication = webApp;
		base.Settings = new SPCorporateCuratedGallerySettings(webApp, useSPSiteAdministration: true);
	}

	internal Guid CreateHostSite(string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, bool overwrite)
	{
		string siteUrl = SPCorporateCuratedGalleryHelper.GenerateHostSiteUrl(webApplication);
		return CreateHostSite(siteUrl, ownerLogin, ownerName, ownerEmail, contactLogin, contactName, contactEmail, lcid, overwrite);
	}

	internal override Guid CreateHostSite(string siteUrl, string title, string description, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, SPQuota quota, bool overwrite)
	{
		EnsureSettingsFeature();
		if (base.HostSiteUrl != null && !overwrite)
		{
			ULS.SendTraceTag(407685u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "A Corporate Curated Gallery site already exists for web application {0}.", WebApplicationName);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteAlreadyExists", base.HostSiteUrl));
		}
		ULS.SendTraceTag(1843675u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Creating Corporate Callery site on web application {0} with URL {1}.", WebApplicationName, siteUrl);
		using SPSite sPSite = webApplication.Sites.Add(siteUrl, title, description, lcid, "APPCATALOG#0", ownerLogin, ownerName, ownerEmail, contactLogin, contactName, contactEmail);
		if (sPSite != null)
		{
			using (SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(sPSite.ID))
			{
				if (quota != null)
				{
					sPSiteAdministration.Quota = quota;
				}
				base.Settings.UpdateSettings(sPSiteAdministration.Site, checkWebTemplate: true);
			}
			ULS.SendTraceTag(407686u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A Corporate Curated Gallery site was created successfully on web application {0}.", WebApplicationName);
			return sPSite.ID;
		}
		ULS.SendTraceTag(407687u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "A Corporate Curated Gallery site was not created successfully on web application {0}.", webApplication.GetResponseUri(SPUrlZone.Default));
		throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteCreationFailedSilently"));
	}

	private void EnsureSettingsFeature()
	{
		SPCorporateCuratedGalleryHelper.EnsureSettingsFeature(webApplication);
	}
}
