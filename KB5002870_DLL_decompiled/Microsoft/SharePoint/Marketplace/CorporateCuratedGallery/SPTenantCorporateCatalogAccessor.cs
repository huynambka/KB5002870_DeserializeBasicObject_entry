using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ClientCallableType(Name = "TenantCorporateCatalogAccessor", ServerTypeId = "97E1FA65-794C-4FE8-8D64-8C91D18CACAB", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
internal class SPTenantCorporateCatalogAccessor : SPCorporateCatalogAccessorBase
{
	private const string SiteCollectionAppCatalogAllowListRelativeUrl = "/Lists/SiteCollectionAppCatalogs";

	private const int AppLimit = 500;

	private SPList siteCollectionAppCatalogAllowList;

	protected override SPAppMetadataCatalogType Catalog => SPAppMetadataCatalogType.Corporate;

	[ClientCallableProperty(Name = "AvailableApps", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal SPCorporateCatalogAppMetadataCollection Client_AvailableApps => new SPCorporateCatalogAppMetadataCollection(GetAllApps(500u, returnUndeployedApps: true, queryAllFields: true));

	[ClientCallableProperty(Name = "SiteCollectionAppCatalogsSites", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
	internal SPSiteCollectionAppCatalogAllowedCollection SiteCollectionAppCatalogsSites => new SPSiteCollectionAppCatalogAllowedCollection(SiteCollectionAppCatalogList);

	private SPList SiteCollectionAppCatalogList
	{
		get
		{
			if (siteCollectionAppCatalogAllowList == null)
			{
				SPResourcePath sPResourcePath = SPResourcePath.Concat(site.ServerRelativePath, SPResourcePath.FromDecodedUrl("/Lists/SiteCollectionAppCatalogs"));
				siteCollectionAppCatalogAllowList = site.RootWeb.TryGetListByPath(sPResourcePath);
				if (siteCollectionAppCatalogAllowList == null)
				{
					ULS.SendTraceTag(25207557u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "A site collection app catalog allow does not exist on the hosting site {0}.", site.RootWeb.ServerRelativeUrl);
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_SiteCollectionsAllowListNotExist", sPResourcePath, hostSiteId));
				}
			}
			return siteCollectionAppCatalogAllowList;
		}
	}

	internal SPTenantCorporateCatalogAccessor(SPWeb clientWeb)
		: this(GetGallerySettings(clientWeb), clientWeb)
	{
	}

	internal SPTenantCorporateCatalogAccessor(SPWeb clientWeb, SPWebApplication webAppForCCG)
		: this(new SPCorporateCuratedGallerySettings(webAppForCCG), clientWeb)
	{
	}

	internal SPTenantCorporateCatalogAccessor(SPCorporateCuratedGallerySettingsBase gallerySettings, SPWeb clientWeb)
	{
		bool flag = gallerySettings is SPTenantCorporateCuratedGallerySettings;
		if (gallerySettings.HostSiteId == Guid.Empty)
		{
			ULS.SendTraceTag(20726294u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Catalog host site has not been created for the current {0}.", flag ? "tenant" : "Web Application");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteNotExist"));
		}
		hostSiteId = gallerySettings.HostSiteId;
		corporateCatalogId = gallerySettings.CorporateCatalogId;
		base.clientWeb = clientWeb;
		try
		{
			if (clientWeb != null)
			{
				site = new SPSite(hostSiteId, clientWeb.Site.Zone);
			}
			else
			{
				site = new SPSite(hostSiteId);
			}
			if (!site.RootWeb.DoesUserHavePermissions(SPBasePermissions.ViewListItems))
			{
				ULS.SendTraceTag(20726295u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "The current user does not have the permission to access Corporate Catalog on {0}", site.Url);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_AccessDenied"));
			}
			if (site.SiteSubscription != null)
			{
				subscriptionId = site.SiteSubscription.Id;
			}
			webApplicationId = site.WebApplication.Id;
		}
		catch (FileNotFoundException e)
		{
			HandleHostSiteNotExist(e, flag);
		}
		catch (DirectoryNotFoundException e2)
		{
			HandleHostSiteNotExist(e2, flag);
		}
	}

	public override void Dispose()
	{
		if (site != null)
		{
			site.Dispose();
			site = null;
		}
	}

	internal static bool IsCorporateCatalogOn(SPWeb web)
	{
		SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
		if (settings.HostSiteId != Guid.Empty)
		{
			return true;
		}
		ULS.SendTraceTag(20726296u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Catalog has not been created for the current {0}.", (web.Site.SiteSubscription != null) ? "tenant" : "Web application");
		return false;
	}

	internal static bool IsCorporateCatalogOn(SPWebApplication webApplication)
	{
		SPCorporateCuratedGallerySettings sPCorporateCuratedGallerySettings = new SPCorporateCuratedGallerySettings(webApplication);
		if (sPCorporateCuratedGallerySettings.HostSiteId != Guid.Empty)
		{
			return true;
		}
		ULS.SendTraceTag(20726297u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Catalog has not been created for the current web application.");
		return false;
	}

	internal static SPCorporateCuratedGallerySettingsBase GetGallerySettings(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.Site.SiteSubscription == null)
		{
			return new SPCorporateCuratedGallerySettings(web.Site.WebApplication);
		}
		return new SPTenantCorporateCuratedGallerySettings(web.Site);
	}

	private static void HandleHostSiteNotExist(Exception e, bool isTenantSite)
	{
		ULS.SendTraceTag(20726298u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Catalog host site for the current {0} has been deleted.", isTenantSite ? "tenant" : "Web application");
		throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteNotExist"), e);
	}

	[ClientCallableMethod(Name = "Add", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ReturnObjectIdentity = true, ResourceUsageHints = ResourceUsageHints.LongOperation)]
	internal SPFile Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFileCreationInformation parameters)
	{
		return Add(parameters);
	}

	internal bool IsSiteCollectionAppCatalogApproved(bool disableCache, Guid siteId)
	{
		bool enabled;
		if (!disableCache)
		{
			if (SPClientSideCachedThirdPartyComponentProvider.TryIsSiteCollectionAppCatalogEnabled(site.SiteSubscription, siteId, out enabled))
			{
				ULS.SendTraceTag(25207554u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Sucessfully return cached value of site collection app catalog, value is {0}", enabled);
				return enabled;
			}
			ULS.SendTraceTag(25207555u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Making a non cached lookup for app catalog");
		}
		enabled = false;
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (SPSiteCollectionAppCatalogAllowedItem siteCollectionAppCatalogsSite in SiteCollectionAppCatalogsSites)
		{
			if (siteCollectionAppCatalogsSite.SiteID == siteId)
			{
				enabled = true;
			}
			hashSet.Add(siteCollectionAppCatalogsSite.SiteID);
		}
		SPClientSideCachedThirdPartyComponentProvider.SetAllowSiteCollectionAppCatalogs(site.SiteSubscription, hashSet);
		ULS.SendTraceTag(25207556u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Site collection app catalog enabled value: {0}", enabled);
		return enabled;
	}
}
