using System;
using System.Security.Permissions;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPSiteCollectionAppCatalogAllowedEventReceiver : SPItemEventReceiver
{
	private static Guid ElevationPermissionsKillSwitch = new Guid("{D79D1709-605F-4F2F-9669-BF9A171F4E17}");

	public override void ItemAdding(SPItemEventProperties properties)
	{
		base.ItemAdding(properties);
		EnsurePermissions(properties);
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		base.ItemUpdating(properties);
		properties.Status = SPEventReceiverStatus.CancelWithError;
		properties.ErrorMessage = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogAllowListUpdatesNotAllowed");
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		base.ItemAdded(properties);
		ULS.SendTraceTag(25207515u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Adding site collection app catalog to site.");
		if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideManifestCacheManagementRefactorKillSwitch, "10/25/2017", "Kill switch for client side component manifest cache management refactor."))
		{
			SPClientSideManifestCacheManager.Instance.ExpireManifestCache(properties.Site.SiteSubscription);
		}
		else
		{
			SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(properties.Site.SiteSubscription);
		}
		SPBasePermissions permsAdded = SPBasePermissions.ManageLists | SPBasePermissions.Open | SPBasePermissions.ManageWeb;
		if (!SPKillSwitch.IsActivated(ElevationPermissionsKillSwitch, "1/25/2018", "Change elevation permissions for creating site collection app catalog kill switch"))
		{
			permsAdded = SPBasePermissions.ViewListItems | SPBasePermissions.ManageLists | SPBasePermissions.Open | SPBasePermissions.ManagePermissions | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.ManageWeb;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(permsAdded))
		{
			try
			{
				if (Guid.TryParse(properties.ListItem[GuidConstants.SiteCollectionAllowedListSiteID] as string, out var result))
				{
					SPSite sPSite = new SPSite(result);
					if (SPSiteCollectionAppCatalogAllowedCollection.IsSiteCollectionFromSameSubscription(sPSite, properties.Site) && sPSite.Features[GuidConstants.SiteCollectionCorporateCatalogFeatureID] == null)
					{
						sPSite.Features.Add(GuidConstants.SiteCollectionCorporateCatalogFeatureID);
						ULS.SendTraceTag(25207516u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Added site collection app catalog to site.");
					}
				}
				else
				{
					ULS.SendTraceTag(25207517u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Could not parse site Id. Value: {0}", properties.ListItem[GuidConstants.SiteCollectionAllowedListSiteID]);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25207518u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Failed to add site colleciton app catalog.  Error: {0}", ex);
				throw;
			}
		}
	}

	private static void EnsurePermissions(SPItemEventProperties properties)
	{
		if (!SPTenantAdmin.IsCurrentUserTenantAdministrator() && !properties.Web.Site.UserIsSiteAdminInSystem)
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogAllowWebManagePermissionRequired");
			ULS.SendTraceTag(25207519u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Action failed because the user requires manage web permissions add or remove from the site collection app catalog allow list");
		}
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		base.ItemDeleting(properties);
		EnsurePermissions(properties);
		if (properties.Status != SPEventReceiverStatus.Continue)
		{
			return;
		}
		ULS.SendTraceTag(25207520u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Removing site collection app catalog from site.");
		if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideManifestCacheManagementRefactorKillSwitch, "10/25/2017", "Kill switch for client side component manifest cache management refactor."))
		{
			SPClientSideManifestCacheManager.Instance.ExpireManifestCache(properties.Site.SiteSubscription);
		}
		else
		{
			SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(properties.Site.SiteSubscription);
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open | SPBasePermissions.ManageWeb))
		{
			try
			{
				if (Guid.TryParse(properties.ListItem[GuidConstants.SiteCollectionAllowedListSiteID] as string, out var result))
				{
					SPSite sPSite = new SPSite(result);
					if (SPSiteCollectionAppCatalogAllowedCollection.IsSiteCollectionFromSameSubscription(sPSite, properties.Site) && sPSite.Features[GuidConstants.SiteCollectionCorporateCatalogFeatureID] != null)
					{
						sPSite.Features.Remove(GuidConstants.SiteCollectionCorporateCatalogFeatureID);
						ULS.SendTraceTag(25207521u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Removed site collection app catalog from site.");
					}
				}
				else
				{
					ULS.SendTraceTag(25207522u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Could not parse site Id. Value: {0}", properties.ListItem[GuidConstants.SiteCollectionAllowedListSiteID]);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25207523u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Failed to remove site colleciton app catalog.  Error: {0}", ex);
			}
		}
	}
}
