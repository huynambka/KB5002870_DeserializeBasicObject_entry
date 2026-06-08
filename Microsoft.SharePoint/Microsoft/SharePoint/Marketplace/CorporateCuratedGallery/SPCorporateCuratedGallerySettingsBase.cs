using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CAB RID: 7339
	internal abstract class SPCorporateCuratedGallerySettingsBase
	{
		// Token: 0x060122D7 RID: 74455 RVA: 0x006FD99A File Offset: 0x006FBB9A
		internal SPCorporateCuratedGallerySettingsBase(bool useSPSiteAdministration)
		{
			this.useSPSiteAdministration = useSPSiteAdministration;
		}

		// Token: 0x17005862 RID: 22626
		// (get) Token: 0x060122D8 RID: 74456 RVA: 0x006FD9A9 File Offset: 0x006FBBA9
		// (set) Token: 0x060122D9 RID: 74457 RVA: 0x006FD9B1 File Offset: 0x006FBBB1
		protected SPUrlZone UrlZone
		{
			get
			{
				return this.urlZone;
			}
			set
			{
				this.urlZone = value;
			}
		}

		// Token: 0x17005863 RID: 22627
		// (get) Token: 0x060122DA RID: 74458 RVA: 0x006FD9BA File Offset: 0x006FBBBA
		internal Uri HostSiteUrl
		{
			get
			{
				this.EnsureUrls();
				return this.hostSiteUrl;
			}
		}

		// Token: 0x17005864 RID: 22628
		// (get) Token: 0x060122DB RID: 74459 RVA: 0x006FD9C8 File Offset: 0x006FBBC8
		internal Uri CorporateCatalogUrl
		{
			get
			{
				this.EnsureUrls();
				return this.corporateCatalogUrl;
			}
		}

		// Token: 0x17005865 RID: 22629
		// (get) Token: 0x060122DC RID: 74460 RVA: 0x006FD9D6 File Offset: 0x006FBBD6
		// (set) Token: 0x060122DD RID: 74461 RVA: 0x006FDA01 File Offset: 0x006FBC01
		internal Guid HostSiteId
		{
			get
			{
				if (this.hostSiteId == Guid.Empty)
				{
					this.hostSiteId = this.GetGuidProperty("__AppCatSiteId");
				}
				return this.hostSiteId;
			}
			set
			{
				this.SetProperty("__AppCatSiteId", value);
				this.hostSiteId = value;
			}
		}

		// Token: 0x17005866 RID: 22630
		// (get) Token: 0x060122DE RID: 74462 RVA: 0x006FDA16 File Offset: 0x006FBC16
		// (set) Token: 0x060122DF RID: 74463 RVA: 0x006FDA41 File Offset: 0x006FBC41
		internal Guid CorporateCatalogId
		{
			get
			{
				if (this.corporateCatalogId == Guid.Empty)
				{
					this.corporateCatalogId = this.GetGuidProperty("__AppCatListId");
				}
				return this.corporateCatalogId;
			}
			set
			{
				this.SetProperty("__AppCatListId", value);
				this.corporateCatalogId = value;
			}
		}

		// Token: 0x060122E0 RID: 74464 RVA: 0x006FDA56 File Offset: 0x006FBC56
		internal void CleanSettings()
		{
			this.RemoveProperty("__AppCatSiteId");
			this.RemoveProperty("__AppCatListId");
			this.OnSettingsCleaned();
		}

		// Token: 0x060122E1 RID: 74465 RVA: 0x006FDA74 File Offset: 0x006FBC74
		internal void UpdateSettings(string siteUrl, bool checkWebTemplate)
		{
			if (this.useSPSiteAdministration)
			{
				using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(siteUrl))
				{
					this.UpdateSettings(spsiteAdministration.Site, checkWebTemplate);
					return;
				}
			}
			using (SPSite spsite = new SPSite(siteUrl))
			{
				using (SPSite spsite2 = new SPSite(spsite.ID, this.UrlZone))
				{
					this.UpdateSettings(spsite2, checkWebTemplate);
				}
			}
		}

		// Token: 0x060122E2 RID: 74466 RVA: 0x006FDB0C File Offset: 0x006FBD0C
		internal void UpdateSettings(SPSite site, bool checkWebTemplate)
		{
			string text = null;
			if (this.IsValidHostSite(site, checkWebTemplate, out text))
			{
				SPMarketplaceSettings spmarketplaceSettings = new SPMarketplaceSettings(this);
				bool canPurchaseApps = spmarketplaceSettings.CanPurchaseApps;
				this.HostSiteId = site.ID;
				this.hostSiteUrl = SPResourcePath.ToUri(site.ServerRelativePath, UriKind.Relative);
				this.hostSiteFullUrl = new Uri(site.Url, UriKind.Absolute);
				spmarketplaceSettings = new SPMarketplaceSettings(this);
				if (!canPurchaseApps && spmarketplaceSettings.CanPurchaseApps)
				{
					SPMarketplaceSettings.SendAppPurchaseDataPointValue(true, site.SiteSubscription != null);
				}
				else if (canPurchaseApps && !spmarketplaceSettings.CanPurchaseApps)
				{
					SPMarketplaceSettings.SendAppPurchaseDataPointValue(false, site.SiteSubscription != null);
				}
				SPList corporateCatalogList = SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(site.RootWeb, false);
				this.CorporateCatalogId = corporateCatalogList.ID;
				this.corporateCatalogUrl = SPResourcePath.ToUri(site.ServerRelativePath, UriKind.Relative);
				this.OnSettingsUpdated();
				return;
			}
			throw new SPException(text);
		}

		// Token: 0x060122E3 RID: 74467 RVA: 0x006FDBE4 File Offset: 0x006FBDE4
		internal bool IsValidHostSite(SPSite site, bool checkWebTemplate, out string errorMessage)
		{
			errorMessage = null;
			if (!this.ValidHostSiteScope(site, out errorMessage))
			{
				return false;
			}
			if (checkWebTemplate && !string.Equals(site.RootWeb.WebTemplateConfiguration, "APPCATALOG#0", StringComparison.Ordinal))
			{
				ULS.SendTraceTag(1680034U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Site {0} was not created by using App Catalog web template.", new object[] { site.Url });
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_UnexpectedWebTemplate", new object[0]);
				return false;
			}
			if (SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(site.RootWeb, false) == null)
			{
				ULS.SendTraceTag(1680035U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "There is no App Catalog on the root web of site {0}", new object[] { site.Url });
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_MissingCorporateCatalog", new object[0]);
				return false;
			}
			if (SPCorporateCuratedGalleryHelper.GetOfficeExtensionCatalog(site.RootWeb) == null)
			{
				ULS.SendTraceTag(1680065U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "There is no Agave Catalog on the root web of site {0}", new object[] { site.Url });
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_MissingOfficeExtensionCatalog", new object[0]);
				return false;
			}
			return true;
		}

		// Token: 0x060122E4 RID: 74468
		internal abstract bool ValidHostSiteScope(SPSite site, out string errorMessage);

		// Token: 0x060122E5 RID: 74469
		internal abstract void SetProperty(string propertyName, Guid propertyValue);

		// Token: 0x060122E6 RID: 74470
		internal abstract void SetProperty(string propertyName, string propertyValue);

		// Token: 0x060122E7 RID: 74471
		internal abstract void RemoveProperty(string propertyName);

		// Token: 0x060122E8 RID: 74472
		internal abstract Guid GetGuidProperty(string propertyName);

		// Token: 0x060122E9 RID: 74473
		internal abstract string GetStringProperty(string propertyName);

		// Token: 0x17005867 RID: 22631
		// (get) Token: 0x060122EA RID: 74474
		internal abstract bool PrerequisitesSatisfied { get; }

		// Token: 0x060122EB RID: 74475 RVA: 0x006FDCFE File Offset: 0x006FBEFE
		internal virtual void OnSettingsUpdated()
		{
		}

		// Token: 0x060122EC RID: 74476 RVA: 0x006FDD00 File Offset: 0x006FBF00
		internal virtual void OnSettingsCleaned()
		{
		}

		// Token: 0x060122ED RID: 74477 RVA: 0x006FDD02 File Offset: 0x006FBF02
		private void ResetUrls()
		{
			this.corporateCatalogUrl = null;
			this.hostSiteUrl = null;
		}

		// Token: 0x060122EE RID: 74478 RVA: 0x006FDD14 File Offset: 0x006FBF14
		private void EnsureUrls()
		{
			if (this.PrerequisitesSatisfied && this.hostSiteUrl == null)
			{
				try
				{
					if (this.useSPSiteAdministration)
					{
						using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(this.HostSiteId))
						{
							if (spsiteAdministration.RootWeb != null)
							{
								this.EnsureUrls(spsiteAdministration.RootWeb);
							}
							goto IL_007C;
						}
					}
					using (SPSite spsite = new SPSite(this.HostSiteId, this.UrlZone))
					{
						if (spsite.RootWeb != null)
						{
							this.EnsureUrls(spsite.RootWeb);
						}
					}
					IL_007C:;
				}
				catch (FileNotFoundException)
				{
					this.ResetUrls();
				}
			}
		}

		// Token: 0x060122EF RID: 74479 RVA: 0x006FDDD0 File Offset: 0x006FBFD0
		private void EnsureUrls(SPWeb rootWeb)
		{
			this.hostSiteUrl = new Uri(rootWeb.ServerRelativeUrl, UriKind.Relative);
			this.hostSiteFullUrl = new Uri(rootWeb.Url, UriKind.Absolute);
			this.corporateCatalogUrl = SPCorporateCuratedGallerySettingsBase.TryGetListServerRelativeUri(rootWeb, this.CorporateCatalogId);
		}

		// Token: 0x060122F0 RID: 74480 RVA: 0x006FDE08 File Offset: 0x006FC008
		private static Uri TryGetListServerRelativeUri(SPWeb web, Guid listId)
		{
			Uri uri = null;
			try
			{
				SPList listById = web.Lists.GetListById(listId, false);
				if (listById != null)
				{
					uri = SPResourcePath.ToUri(listById.RootFolder.ServerRelativePath, UriKind.Relative);
				}
			}
			catch (DirectoryNotFoundException)
			{
			}
			return uri;
		}

		// Token: 0x17005868 RID: 22632
		// (get) Token: 0x060122F1 RID: 74481 RVA: 0x006FDE50 File Offset: 0x006FC050
		internal Uri HostSiteFullUrl
		{
			get
			{
				if (this.hostSiteFullUrl == null)
				{
					this.EnsureUrls();
				}
				return this.hostSiteFullUrl;
			}
		}

		// Token: 0x0400BD19 RID: 48409
		private Guid hostSiteId;

		// Token: 0x0400BD1A RID: 48410
		private Guid corporateCatalogId;

		// Token: 0x0400BD1B RID: 48411
		private Uri hostSiteUrl;

		// Token: 0x0400BD1C RID: 48412
		private Uri hostSiteFullUrl;

		// Token: 0x0400BD1D RID: 48413
		private Uri corporateCatalogUrl;

		// Token: 0x0400BD1E RID: 48414
		private bool useSPSiteAdministration;

		// Token: 0x0400BD1F RID: 48415
		private SPUrlZone urlZone;
	}
}
