using System;
using System.Collections.Generic;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal sealed class SPSiteCollectionAppCatalogFeatureReceiver : SPFeatureReceiver
{
	private static readonly Guid SetClientSideAssetLibrarySiteCollectionAppCatalogPermissionsKillSwitch = new Guid("cab92dfe-334a-4eac-94c0-80647382d11a");

	private SPLog log;

	private SPLog Log
	{
		get
		{
			if (log == null)
			{
				log = SPLog.GetInstance(GetType());
			}
			return log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog"))
		{
			throw new SPException("This feature is not available yet");
		}
		if (properties != null && properties.Feature != null)
		{
			if (properties.Feature.Parent is SPSite sPSite)
			{
				if (!SPClientSideFrameworkFlights.IsSiteCollectionAppCatalogFlightEnabled(sPSite, out var reason))
				{
					throw new SPException(reason);
				}
				if (sPSite.RootWeb.Features[GuidConstants.CorporateCatalogFeatureID] != null)
				{
					throw new SPException(SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogEnabledInTenantAppCatalogError"));
				}
				SPTenantCorporateCatalogAccessor sPTenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(sPSite.RootWeb);
				if (!sPTenantCorporateCatalogAccessor.IsSiteCollectionAppCatalogApproved(disableCache: true, sPSite.ID))
				{
					throw new SPException(SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogNotApprovedError"));
				}
				if (!SPKillSwitch.IsActivated(SetClientSideAssetLibrarySiteCollectionAppCatalogPermissionsKillSwitch, "11/21/2017", "Add client side asset library to the site collection app catalog."))
				{
					SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryPermissions(sPSite.RootWeb);
				}
			}
			else
			{
				Log.ErrorTag(25810590u, "FeatureActivated: site is null.");
			}
		}
		else
		{
			Log.ErrorTag(25810591u, "FeatureActivated: properties or properties.Feature is null.");
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (SPKillSwitch.IsActivated(SetClientSideAssetLibrarySiteCollectionAppCatalogPermissionsKillSwitch, "11/21/2017", "Add client side asset library to the site collection app catalog."))
		{
			return;
		}
		if (properties != null && properties.Feature != null)
		{
			if (properties.Feature.Parent is SPSite { RootWeb: var rootWeb })
			{
				Log.InfoTag(25810592u, "FeatureUpgrading: Begin {0} [SPWeb Url={1}]", upgradeActionName, rootWeb.Url);
				string text;
				if ((text = upgradeActionName) != null && text == "SetClientSideAssetLibraryPermissions")
				{
					SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryPermissions(rootWeb);
				}
				Log.InfoTag(25810593u, "FeatureUpgrading: End {0}", upgradeActionName);
			}
			else
			{
				Log.ErrorTag(25810594u, "FeatureUpgrading: site is null.");
			}
		}
		else
		{
			Log.ErrorTag(25810595u, "FeatureUpgrading: properties or properties.Feature is null.");
		}
	}
}
