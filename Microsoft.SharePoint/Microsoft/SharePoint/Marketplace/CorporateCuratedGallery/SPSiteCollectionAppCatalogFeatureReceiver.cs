using System;
using System.Collections.Generic;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CB9 RID: 7353
	internal sealed class SPSiteCollectionAppCatalogFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17005889 RID: 22665
		// (get) Token: 0x06012377 RID: 74615 RVA: 0x00700A8B File Offset: 0x006FEC8B
		private SPLog Log
		{
			get
			{
				if (this.log == null)
				{
					this.log = SPLog.GetInstance(base.GetType());
				}
				return this.log;
			}
		}

		// Token: 0x06012378 RID: 74616 RVA: 0x00700AAC File Offset: 0x006FECAC
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			if (SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog"))
			{
				throw new SPException("This feature is not available yet");
			}
			if (properties != null && properties.Feature != null)
			{
				SPSite spsite = properties.Feature.Parent as SPSite;
				if (spsite == null)
				{
					this.Log.ErrorTag(25810590U, "FeatureActivated: site is null.");
					return;
				}
				string text;
				if (!SPClientSideFrameworkFlights.IsSiteCollectionAppCatalogFlightEnabled(spsite, out text))
				{
					throw new SPException(text);
				}
				if (spsite.RootWeb.Features[GuidConstants.CorporateCatalogFeatureID] != null)
				{
					throw new SPException(SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogEnabledInTenantAppCatalogError", new object[0]));
				}
				SPTenantCorporateCatalogAccessor sptenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(spsite.RootWeb);
				if (!sptenantCorporateCatalogAccessor.IsSiteCollectionAppCatalogApproved(true, spsite.ID))
				{
					throw new SPException(SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogNotApprovedError", new object[0]));
				}
				if (!SPKillSwitch.IsActivated(SPSiteCollectionAppCatalogFeatureReceiver.SetClientSideAssetLibrarySiteCollectionAppCatalogPermissionsKillSwitch, "11/21/2017", "Add client side asset library to the site collection app catalog."))
				{
					SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryPermissions(spsite.RootWeb);
					return;
				}
			}
			else
			{
				this.Log.ErrorTag(25810591U, "FeatureActivated: properties or properties.Feature is null.");
			}
		}

		// Token: 0x06012379 RID: 74617 RVA: 0x00700BC0 File Offset: 0x006FEDC0
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			if (!SPKillSwitch.IsActivated(SPSiteCollectionAppCatalogFeatureReceiver.SetClientSideAssetLibrarySiteCollectionAppCatalogPermissionsKillSwitch, "11/21/2017", "Add client side asset library to the site collection app catalog."))
			{
				if (properties != null && properties.Feature != null)
				{
					SPSite spsite = properties.Feature.Parent as SPSite;
					if (spsite != null)
					{
						SPWeb rootWeb = spsite.RootWeb;
						this.Log.InfoTag(25810592U, "FeatureUpgrading: Begin {0} [SPWeb Url={1}]", new object[] { upgradeActionName, rootWeb.Url });
						if (upgradeActionName != null && upgradeActionName == "SetClientSideAssetLibraryPermissions")
						{
							SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryPermissions(rootWeb);
						}
						this.Log.InfoTag(25810593U, "FeatureUpgrading: End {0}", new object[] { upgradeActionName });
						return;
					}
					this.Log.ErrorTag(25810594U, "FeatureUpgrading: site is null.");
					return;
				}
				else
				{
					this.Log.ErrorTag(25810595U, "FeatureUpgrading: properties or properties.Feature is null.");
				}
			}
		}

		// Token: 0x0400BD73 RID: 48499
		private static readonly Guid SetClientSideAssetLibrarySiteCollectionAppCatalogPermissionsKillSwitch = new Guid("cab92dfe-334a-4eac-94c0-80647382d11a");

		// Token: 0x0400BD74 RID: 48500
		private SPLog log;
	}
}
