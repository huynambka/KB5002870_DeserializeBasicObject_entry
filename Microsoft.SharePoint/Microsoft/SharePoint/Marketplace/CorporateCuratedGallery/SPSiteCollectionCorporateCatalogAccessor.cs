using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001C9A RID: 7322
	[ClientCallableType(Name = "SiteCollectionCorporateCatalogAccessor", ServerTypeId = "D7C291F0-684B-4295-B64F-7610F5E4086A", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
	internal class SPSiteCollectionCorporateCatalogAccessor : SPCorporateCatalogAccessorBase
	{
		// Token: 0x06012195 RID: 74133 RVA: 0x006F6378 File Offset: 0x006F4578
		internal SPSiteCollectionCorporateCatalogAccessor(SPWeb clientWeb)
		{
			if (clientWeb == null)
			{
				throw new ArgumentNullException("clientWeb");
			}
			this.hostSiteId = clientWeb.Site.ID;
			this.clientWeb = clientWeb;
			this.site = clientWeb.Site;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems | SPBasePermissions.Open | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseRemoteAPIs))
			{
				SPList corporateCatalogList = SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(clientWeb.Site.RootWeb, true);
				if (corporateCatalogList != null)
				{
					this.corporateCatalogId = corporateCatalogList.ID;
				}
				else
				{
					ULS.SendTraceTag(20726293U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Component manifest not found in site collection app catalog");
				}
			}
			if (clientWeb.Site.SiteSubscription != null)
			{
				this.subscriptionId = clientWeb.Site.SiteSubscription.Id;
			}
			this.webApplicationId = clientWeb.Site.WebApplication.Id;
		}

		// Token: 0x06012196 RID: 74134 RVA: 0x006F6460 File Offset: 0x006F4660
		public override void Dispose()
		{
		}

		// Token: 0x1700580B RID: 22539
		// (get) Token: 0x06012197 RID: 74135 RVA: 0x006F6462 File Offset: 0x006F4662
		protected override SPAppMetadataCatalogType Catalog
		{
			get
			{
				return SPAppMetadataCatalogType.SiteCollectionCorporate;
			}
		}

		// Token: 0x06012198 RID: 74136 RVA: 0x006F6468 File Offset: 0x006F4668
		internal static bool IsCorporateCatalogOn(SPWeb web, bool disableCache = false)
		{
			if (web != null)
			{
				if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && web.Site != null && web.Site.Features[GuidConstants.SiteCollectionCorporateCatalogFeatureID] != null)
				{
					string text;
					if (SPClientSideFrameworkFlights.IsSiteCollectionAppCatalogFlightEnabled(web.Site, out text))
					{
						SPTenantCorporateCatalogAccessor sptenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(web);
						if (sptenantCorporateCatalogAccessor.IsSiteCollectionAppCatalogApproved(disableCache, web.Site.ID))
						{
							return true;
						}
						ULS.SendTraceTag(25207552U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Site ID {0} has not been approved for the site collection app catalog", new object[] { web.Site.ID });
					}
					else
					{
						ULS.SendTraceTag(22157441U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Site collection app catalog not available: {0}", new object[] { text });
					}
				}
				else
				{
					ULS.SendTraceTag(25207553U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Site collection app catalog Feature not enabled");
				}
			}
			return false;
		}

		// Token: 0x1700580C RID: 22540
		// (get) Token: 0x06012199 RID: 74137 RVA: 0x006F6553 File Offset: 0x006F4753
		[ClientCallableProperty(Name = "AvailableApps", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal SPCorporateCatalogAppMetadataCollection Client_AvailableApps
		{
			get
			{
				return new SPCorporateCatalogAppMetadataCollection(base.GetAllApps(500U, true, true));
			}
		}

		// Token: 0x0601219A RID: 74138 RVA: 0x006F6567 File Offset: 0x006F4767
		[ClientCallableMethod(Name = "Add", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ReturnObjectIdentity = true, ResourceUsageHints = ResourceUsageHints.LongOperation)]
		internal SPFile Add_Client([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")] SPFileCreationInformation parameters)
		{
			return base.Add(parameters);
		}

		// Token: 0x0400BCE1 RID: 48353
		private const int AppLimit = 500;
	}
}
