using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001C99 RID: 7321
	[ClientCallableType(Name = "TenantCorporateCatalogAccessor", ServerTypeId = "97E1FA65-794C-4FE8-8D64-8C91D18CACAB", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
	internal class SPTenantCorporateCatalogAccessor : SPCorporateCatalogAccessorBase
	{
		// Token: 0x06012187 RID: 74119 RVA: 0x006F5E80 File Offset: 0x006F4080
		internal SPTenantCorporateCatalogAccessor(SPWeb clientWeb)
			: this(SPTenantCorporateCatalogAccessor.GetGallerySettings(clientWeb), clientWeb)
		{
		}

		// Token: 0x06012188 RID: 74120 RVA: 0x006F5E8F File Offset: 0x006F408F
		internal SPTenantCorporateCatalogAccessor(SPWeb clientWeb, SPWebApplication webAppForCCG)
			: this(new SPCorporateCuratedGallerySettings(webAppForCCG), clientWeb)
		{
		}

		// Token: 0x06012189 RID: 74121 RVA: 0x006F5EA0 File Offset: 0x006F40A0
		internal SPTenantCorporateCatalogAccessor(SPCorporateCuratedGallerySettingsBase gallerySettings, SPWeb clientWeb)
		{
			bool flag = gallerySettings is SPTenantCorporateCuratedGallerySettings;
			if (gallerySettings.HostSiteId == Guid.Empty)
			{
				ULS.SendTraceTag(20726294U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Catalog host site has not been created for the current {0}.", new object[] { flag ? "tenant" : "Web Application" });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteNotExist", new object[0]));
			}
			this.hostSiteId = gallerySettings.HostSiteId;
			this.corporateCatalogId = gallerySettings.CorporateCatalogId;
			this.clientWeb = clientWeb;
			try
			{
				if (clientWeb != null)
				{
					this.site = new SPSite(this.hostSiteId, clientWeb.Site.Zone);
				}
				else
				{
					this.site = new SPSite(this.hostSiteId);
				}
				if (!this.site.RootWeb.DoesUserHavePermissions(SPBasePermissions.ViewListItems))
				{
					ULS.SendTraceTag(20726295U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "The current user does not have the permission to access Corporate Catalog on {0}", new object[] { this.site.Url });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_AccessDenied", new object[0]));
				}
				if (this.site.SiteSubscription != null)
				{
					this.subscriptionId = this.site.SiteSubscription.Id;
				}
				this.webApplicationId = this.site.WebApplication.Id;
			}
			catch (FileNotFoundException ex)
			{
				SPTenantCorporateCatalogAccessor.HandleHostSiteNotExist(ex, flag);
			}
			catch (DirectoryNotFoundException ex2)
			{
				SPTenantCorporateCatalogAccessor.HandleHostSiteNotExist(ex2, flag);
			}
		}

		// Token: 0x0601218A RID: 74122 RVA: 0x006F603C File Offset: 0x006F423C
		public override void Dispose()
		{
			if (this.site != null)
			{
				this.site.Dispose();
				this.site = null;
			}
		}

		// Token: 0x17005807 RID: 22535
		// (get) Token: 0x0601218B RID: 74123 RVA: 0x006F6058 File Offset: 0x006F4258
		protected override SPAppMetadataCatalogType Catalog
		{
			get
			{
				return SPAppMetadataCatalogType.Corporate;
			}
		}

		// Token: 0x0601218C RID: 74124 RVA: 0x006F605C File Offset: 0x006F425C
		internal static bool IsCorporateCatalogOn(SPWeb web)
		{
			SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
			if (settings.HostSiteId != Guid.Empty)
			{
				return true;
			}
			ULS.SendTraceTag(20726296U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Catalog has not been created for the current {0}.", new object[] { (web.Site.SiteSubscription != null) ? "tenant" : "Web application" });
			return false;
		}

		// Token: 0x0601218D RID: 74125 RVA: 0x006F60C0 File Offset: 0x006F42C0
		internal static bool IsCorporateCatalogOn(SPWebApplication webApplication)
		{
			SPCorporateCuratedGallerySettings spcorporateCuratedGallerySettings = new SPCorporateCuratedGallerySettings(webApplication);
			if (spcorporateCuratedGallerySettings.HostSiteId != Guid.Empty)
			{
				return true;
			}
			ULS.SendTraceTag(20726297U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Catalog has not been created for the current web application.");
			return false;
		}

		// Token: 0x0601218E RID: 74126 RVA: 0x006F60FF File Offset: 0x006F42FF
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

		// Token: 0x0601218F RID: 74127 RVA: 0x006F6138 File Offset: 0x006F4338
		private static void HandleHostSiteNotExist(Exception e, bool isTenantSite)
		{
			ULS.SendTraceTag(20726298U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Catalog host site for the current {0} has been deleted.", new object[] { isTenantSite ? "tenant" : "Web application" });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_HostSiteNotExist", new object[0]), e);
		}

		// Token: 0x17005808 RID: 22536
		// (get) Token: 0x06012190 RID: 74128 RVA: 0x006F6190 File Offset: 0x006F4390
		[ClientCallableProperty(Name = "AvailableApps", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal SPCorporateCatalogAppMetadataCollection Client_AvailableApps
		{
			get
			{
				return new SPCorporateCatalogAppMetadataCollection(base.GetAllApps(500U, true, true));
			}
		}

		// Token: 0x06012191 RID: 74129 RVA: 0x006F61A4 File Offset: 0x006F43A4
		[ClientCallableMethod(Name = "Add", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ReturnObjectIdentity = true, ResourceUsageHints = ResourceUsageHints.LongOperation)]
		internal SPFile Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "parameters must not be null")] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPFileCreationInformation parameters)
		{
			return base.Add(parameters);
		}

		// Token: 0x17005809 RID: 22537
		// (get) Token: 0x06012192 RID: 74130 RVA: 0x006F61AD File Offset: 0x006F43AD
		[ClientCallableProperty(Name = "SiteCollectionAppCatalogsSites", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
		internal SPSiteCollectionAppCatalogAllowedCollection SiteCollectionAppCatalogsSites
		{
			get
			{
				return new SPSiteCollectionAppCatalogAllowedCollection(this.SiteCollectionAppCatalogList);
			}
		}

		// Token: 0x06012193 RID: 74131 RVA: 0x006F61BC File Offset: 0x006F43BC
		internal bool IsSiteCollectionAppCatalogApproved(bool disableCache, Guid siteId)
		{
			bool flag;
			if (!disableCache)
			{
				if (SPClientSideCachedThirdPartyComponentProvider.TryIsSiteCollectionAppCatalogEnabled(this.site.SiteSubscription, siteId, out flag))
				{
					ULS.SendTraceTag(25207554U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Sucessfully return cached value of site collection app catalog, value is {0}", new object[] { flag });
					return flag;
				}
				ULS.SendTraceTag(25207555U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Making a non cached lookup for app catalog");
			}
			flag = false;
			HashSet<Guid> hashSet = new HashSet<Guid>();
			foreach (SPSiteCollectionAppCatalogAllowedItem spsiteCollectionAppCatalogAllowedItem in this.SiteCollectionAppCatalogsSites)
			{
				if (spsiteCollectionAppCatalogAllowedItem.SiteID == siteId)
				{
					flag = true;
				}
				hashSet.Add(spsiteCollectionAppCatalogAllowedItem.SiteID);
			}
			SPClientSideCachedThirdPartyComponentProvider.SetAllowSiteCollectionAppCatalogs(this.site.SiteSubscription, hashSet);
			ULS.SendTraceTag(25207556U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Site collection app catalog enabled value: {0}", new object[] { flag });
			return flag;
		}

		// Token: 0x1700580A RID: 22538
		// (get) Token: 0x06012194 RID: 74132 RVA: 0x006F62C0 File Offset: 0x006F44C0
		private SPList SiteCollectionAppCatalogList
		{
			get
			{
				if (this.siteCollectionAppCatalogAllowList == null)
				{
					SPResourcePath spresourcePath = SPResourcePath.Concat(this.site.ServerRelativePath, SPResourcePath.FromDecodedUrl("/Lists/SiteCollectionAppCatalogs"));
					this.siteCollectionAppCatalogAllowList = this.site.RootWeb.TryGetListByPath(spresourcePath);
					if (this.siteCollectionAppCatalogAllowList == null)
					{
						ULS.SendTraceTag(25207557U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "A site collection app catalog allow does not exist on the hosting site {0}.", new object[] { this.site.RootWeb.ServerRelativeUrl });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_SiteCollectionsAllowListNotExist", new object[] { spresourcePath, this.hostSiteId }));
					}
				}
				return this.siteCollectionAppCatalogAllowList;
			}
		}

		// Token: 0x0400BCDE RID: 48350
		private const string SiteCollectionAppCatalogAllowListRelativeUrl = "/Lists/SiteCollectionAppCatalogs";

		// Token: 0x0400BCDF RID: 48351
		private const int AppLimit = 500;

		// Token: 0x0400BCE0 RID: 48352
		private SPList siteCollectionAppCatalogAllowList;
	}
}
