using System;
using System.Security.Permissions;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CB7 RID: 7351
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPSiteCollectionAppCatalogAllowedEventReceiver : SPItemEventReceiver
	{
		// Token: 0x0601236A RID: 74602 RVA: 0x00700665 File Offset: 0x006FE865
		public override void ItemAdding(SPItemEventProperties properties)
		{
			base.ItemAdding(properties);
			SPSiteCollectionAppCatalogAllowedEventReceiver.EnsurePermissions(properties);
		}

		// Token: 0x0601236B RID: 74603 RVA: 0x00700674 File Offset: 0x006FE874
		public override void ItemUpdating(SPItemEventProperties properties)
		{
			base.ItemUpdating(properties);
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogAllowListUpdatesNotAllowed", new object[0]);
		}

		// Token: 0x0601236C RID: 74604 RVA: 0x0070069C File Offset: 0x006FE89C
		public override void ItemAdded(SPItemEventProperties properties)
		{
			base.ItemAdded(properties);
			ULS.SendTraceTag(25207515U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Adding site collection app catalog to site.");
			if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideManifestCacheManagementRefactorKillSwitch, "10/25/2017", "Kill switch for client side component manifest cache management refactor."))
			{
				SPClientSideManifestCacheManager.Instance.ExpireManifestCache(properties.Site.SiteSubscription);
			}
			else
			{
				SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(properties.Site.SiteSubscription);
			}
			SPBasePermissions spbasePermissions = SPBasePermissions.ManageLists | SPBasePermissions.Open | SPBasePermissions.ManageWeb;
			if (!SPKillSwitch.IsActivated(SPSiteCollectionAppCatalogAllowedEventReceiver.ElevationPermissionsKillSwitch, "1/25/2018", "Change elevation permissions for creating site collection app catalog kill switch"))
			{
				spbasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.ManageLists | SPBasePermissions.Open | SPBasePermissions.ManagePermissions | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.ManageWeb;
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(spbasePermissions))
			{
				try
				{
					Guid guid;
					if (Guid.TryParse(properties.ListItem[GuidConstants.SiteCollectionAllowedListSiteID] as string, out guid))
					{
						SPSite spsite = new SPSite(guid);
						if (SPSiteCollectionAppCatalogAllowedCollection.IsSiteCollectionFromSameSubscription(spsite, properties.Site) && spsite.Features[GuidConstants.SiteCollectionCorporateCatalogFeatureID] == null)
						{
							spsite.Features.Add(GuidConstants.SiteCollectionCorporateCatalogFeatureID);
							ULS.SendTraceTag(25207516U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Added site collection app catalog to site.");
						}
					}
					else
					{
						ULS.SendTraceTag(25207517U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Could not parse site Id. Value: {0}", new object[] { properties.ListItem[GuidConstants.SiteCollectionAllowedListSiteID] });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25207518U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Failed to add site colleciton app catalog.  Error: {0}", new object[] { ex });
					throw;
				}
			}
		}

		// Token: 0x0601236D RID: 74605 RVA: 0x00700828 File Offset: 0x006FEA28
		private static void EnsurePermissions(SPItemEventProperties properties)
		{
			if (!SPTenantAdmin.IsCurrentUserTenantAdministrator() && !properties.Web.Site.UserIsSiteAdminInSystem)
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogAllowWebManagePermissionRequired", new object[0]);
				ULS.SendTraceTag(25207519U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Action failed because the user requires manage web permissions add or remove from the site collection app catalog allow list");
			}
		}

		// Token: 0x0601236E RID: 74606 RVA: 0x00700884 File Offset: 0x006FEA84
		public override void ItemDeleting(SPItemEventProperties properties)
		{
			base.ItemDeleting(properties);
			SPSiteCollectionAppCatalogAllowedEventReceiver.EnsurePermissions(properties);
			if (properties.Status == SPEventReceiverStatus.Continue)
			{
				ULS.SendTraceTag(25207520U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Removing site collection app catalog from site.");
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
						Guid guid;
						if (Guid.TryParse(properties.ListItem[GuidConstants.SiteCollectionAllowedListSiteID] as string, out guid))
						{
							SPSite spsite = new SPSite(guid);
							if (SPSiteCollectionAppCatalogAllowedCollection.IsSiteCollectionFromSameSubscription(spsite, properties.Site) && spsite.Features[GuidConstants.SiteCollectionCorporateCatalogFeatureID] != null)
							{
								spsite.Features.Remove(GuidConstants.SiteCollectionCorporateCatalogFeatureID);
								ULS.SendTraceTag(25207521U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Removed site collection app catalog from site.");
							}
						}
						else
						{
							ULS.SendTraceTag(25207522U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Could not parse site Id. Value: {0}", new object[] { properties.ListItem[GuidConstants.SiteCollectionAllowedListSiteID] });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(25207523U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Failed to remove site colleciton app catalog.  Error: {0}", new object[] { ex });
					}
				}
			}
		}

		// Token: 0x0400BD71 RID: 48497
		private static Guid ElevationPermissionsKillSwitch = new Guid("{D79D1709-605F-4F2F-9669-BF9A171F4E17}");
	}
}
