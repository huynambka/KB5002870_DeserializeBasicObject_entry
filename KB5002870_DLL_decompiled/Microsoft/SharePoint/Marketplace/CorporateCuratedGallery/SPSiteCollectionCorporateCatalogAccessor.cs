using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ClientCallableType(Name = "SiteCollectionCorporateCatalogAccessor", ServerTypeId = "D7C291F0-684B-4295-B64F-7610F5E4086A", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
internal class SPSiteCollectionCorporateCatalogAccessor : SPCorporateCatalogAccessorBase
{
	private const int AppLimit = 500;

	protected override SPAppMetadataCatalogType Catalog => SPAppMetadataCatalogType.SiteCollectionCorporate;

	[ClientCallableProperty(Name = "AvailableApps", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal SPCorporateCatalogAppMetadataCollection Client_AvailableApps => new SPCorporateCatalogAppMetadataCollection(GetAllApps(500u, returnUndeployedApps: true, queryAllFields: true));

	internal SPSiteCollectionCorporateCatalogAccessor(SPWeb clientWeb)
	{
		if (clientWeb == null)
		{
			throw new ArgumentNullException("clientWeb");
		}
		hostSiteId = clientWeb.Site.ID;
		base.clientWeb = clientWeb;
		site = clientWeb.Site;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems | SPBasePermissions.Open | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseRemoteAPIs))
		{
			SPList corporateCatalogList = SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(clientWeb.Site.RootWeb, siteCollectionCatalog: true);
			if (corporateCatalogList != null)
			{
				corporateCatalogId = corporateCatalogList.ID;
			}
			else
			{
				ULS.SendTraceTag(20726293u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Component manifest not found in site collection app catalog");
			}
		}
		if (clientWeb.Site.SiteSubscription != null)
		{
			subscriptionId = clientWeb.Site.SiteSubscription.Id;
		}
		webApplicationId = clientWeb.Site.WebApplication.Id;
	}

	public override void Dispose()
	{
	}

	internal static bool IsCorporateCatalogOn(SPWeb web, bool disableCache = false)
	{
		if (web != null)
		{
			if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && web.Site != null && web.Site.Features[GuidConstants.SiteCollectionCorporateCatalogFeatureID] != null)
			{
				if (SPClientSideFrameworkFlights.IsSiteCollectionAppCatalogFlightEnabled(web.Site, out var reason))
				{
					SPTenantCorporateCatalogAccessor sPTenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(web);
					if (sPTenantCorporateCatalogAccessor.IsSiteCollectionAppCatalogApproved(disableCache, web.Site.ID))
					{
						return true;
					}
					ULS.SendTraceTag(25207552u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Site ID {0} has not been approved for the site collection app catalog", web.Site.ID);
				}
				else
				{
					ULS.SendTraceTag(22157441u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Site collection app catalog not available: {0}", reason);
				}
			}
			else
			{
				ULS.SendTraceTag(25207553u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Site collection app catalog Feature not enabled");
			}
		}
		return false;
	}

	[ClientCallableMethod(Name = "Add", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ReturnObjectIdentity = true, ResourceUsageHints = ResourceUsageHints.LongOperation)]
	internal SPFile Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFileCreationInformation parameters)
	{
		return Add(parameters);
	}
}
