using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001D05 RID: 7429
	internal class SPMarketplaceSettings : IDisposable
	{
		// Token: 0x060125E7 RID: 75239 RVA: 0x0070CC24 File Offset: 0x0070AE24
		internal SPMarketplaceSettings(SPWeb clientWeb)
			: this(SPCorporateCuratedGallerySettingsFactory.GetSettings(clientWeb))
		{
		}

		// Token: 0x060125E8 RID: 75240 RVA: 0x0070CC32 File Offset: 0x0070AE32
		internal SPMarketplaceSettings(SPWebApplication webApp)
			: this(new SPCorporateCuratedGallerySettings(webApp))
		{
		}

		// Token: 0x060125E9 RID: 75241 RVA: 0x0070CD00 File Offset: 0x0070AF00
		internal SPMarketplaceSettings(SPCorporateCuratedGallerySettingsBase corporateCuratedGallerySettings)
		{
			SPMarketplaceSettings <>4__this = this;
			if (corporateCuratedGallerySettings.HostSiteId != Guid.Empty)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					try
					{
						<>4__this.site = new SPSite(corporateCuratedGallerySettings.HostSiteId);
						if (<>4__this.site != null && <>4__this.site.RootWeb != null)
						{
							<>4__this.hostSiteId = <>4__this.site.ID;
						}
					}
					catch (FileNotFoundException)
					{
						ULS.SendTraceTag(2488095U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Cannot find app catalog site with Id {0}.", new object[] { corporateCuratedGallerySettings.HostSiteId });
						<>4__this.hostSiteId = Guid.Empty;
					}
				});
			}
		}

		// Token: 0x060125EA RID: 75242 RVA: 0x0070CD6D File Offset: 0x0070AF6D
		public void Dispose()
		{
			if (this.site != null)
			{
				this.site.Dispose();
				this.site = null;
			}
		}

		// Token: 0x1700593B RID: 22843
		// (get) Token: 0x060125EB RID: 75243 RVA: 0x0070CD89 File Offset: 0x0070AF89
		internal bool HostSiteExist
		{
			get
			{
				return this.hostSiteId != Guid.Empty;
			}
		}

		// Token: 0x1700593C RID: 22844
		// (get) Token: 0x060125EC RID: 75244 RVA: 0x0070CDE0 File Offset: 0x0070AFE0
		internal SPResourcePath AppRequestsListFullPath
		{
			get
			{
				if (SPResourcePath.IsNullOrEmpty(this.appRequestsListFullPath) && this.HostSiteExist)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						SPList listByTemplateFeatureId = SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureId(this.site.RootWeb, "334DFC83-8655-48A1-B79D-68B7F6C63222");
						if (listByTemplateFeatureId != null)
						{
							this.appRequestsListFullPath = this.site.MakeFullUrl(listByTemplateFeatureId.RootFolder.ServerRelativePath);
						}
					});
				}
				return this.appRequestsListFullPath;
			}
		}

		// Token: 0x1700593D RID: 22845
		// (get) Token: 0x060125ED RID: 75245 RVA: 0x0070CE6C File Offset: 0x0070B06C
		internal bool CanPurchaseApps
		{
			get
			{
				if (this.canPurchaseApps == null)
				{
					if (this.HostSiteExist)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							string text = this.site.RootWeb.Properties["__AppPurchaseEnabled"];
							bool flag;
							if (!bool.TryParse(text, out flag))
							{
								this.canPurchaseApps = new bool?(true);
								return;
							}
							this.canPurchaseApps = new bool?(flag);
						});
					}
					else
					{
						this.canPurchaseApps = new bool?(true);
					}
				}
				return this.canPurchaseApps.Value;
			}
		}

		// Token: 0x060125EE RID: 75246 RVA: 0x0070CEBF File Offset: 0x0070B0BF
		internal static void CheckMarketplaceConnection()
		{
			if (!SPMarketplaceSettings.IsMarketplaceConnectionEnabled())
			{
				ULS.SendTraceTag(1980547U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Public app marketplace is disabled for this farm.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "MarketplaceSettingsException_MarketplaceDisabled", new object[0]));
			}
		}

		// Token: 0x060125EF RID: 75247 RVA: 0x0070CEFC File Offset: 0x0070B0FC
		internal static string GetUniqueCatalogId(SPSite site)
		{
			SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(site);
			return settings.GetStringProperty("__MarketplaceUniqueCatId");
		}

		// Token: 0x060125F0 RID: 75248 RVA: 0x0070CF1C File Offset: 0x0070B11C
		internal static void SetUniqueCatalogId(SPSite site, string uniqueCatalogId)
		{
			SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(site);
			settings.SetProperty("__MarketplaceUniqueCatId", uniqueCatalogId);
		}

		// Token: 0x060125F1 RID: 75249 RVA: 0x0070CF3C File Offset: 0x0070B13C
		internal static bool IsAppAcquisitionEnabled(SPWeb web)
		{
			SPMarketplaceSettings spmarketplaceSettings = new SPMarketplaceSettings(web);
			return spmarketplaceSettings.CanPurchaseApps;
		}

		// Token: 0x060125F2 RID: 75250 RVA: 0x0070CF58 File Offset: 0x0070B158
		internal static bool IsAppAcquisitionEnabled(SPWebApplication webApplication)
		{
			SPMarketplaceSettings spmarketplaceSettings = new SPMarketplaceSettings(webApplication);
			return spmarketplaceSettings.CanPurchaseApps;
		}

		// Token: 0x060125F3 RID: 75251 RVA: 0x0070CF74 File Offset: 0x0070B174
		internal static bool IsAppAcquisitionEnabled(SPSiteSubscription siteSubscription)
		{
			SPMarketplaceSettings spmarketplaceSettings = new SPMarketplaceSettings(new SPTenantCorporateCuratedGallerySettings(siteSubscription));
			return spmarketplaceSettings.CanPurchaseApps;
		}

		// Token: 0x060125F4 RID: 75252 RVA: 0x0070CF94 File Offset: 0x0070B194
		internal static bool IsMarketplaceConnectionEnabled()
		{
			OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
			return !(officeProxySettings != null) || officeProxySettings.MarketplaceConnectionEnabled;
		}

		// Token: 0x060125F5 RID: 75253 RVA: 0x0070CFBC File Offset: 0x0070B1BC
		internal static void SetMarketplaceConnectionSettings(bool enable)
		{
			OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings(false);
			if (officeProxySettings == null)
			{
				officeProxySettings = new OfficeProxySettings();
			}
			officeProxySettings.MarketplaceConnectionEnabled = enable;
			OfficeProxySettings.PersistOfficeProxySettings(officeProxySettings);
		}

		// Token: 0x060125F6 RID: 75254 RVA: 0x0070CFEC File Offset: 0x0070B1EC
		internal void SetAppAcquisitionFlag(bool enable)
		{
			if (enable == this.CanPurchaseApps)
			{
				return;
			}
			if (!enable && !this.HostSiteExist)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "MarketplaceSettings_MissingCorporateCatalogSite", new object[0]));
			}
			using (SPWeb spweb = this.site.OpenWeb())
			{
				try
				{
					if (!enable)
					{
						this.ConfigAppRequestsList(spweb);
					}
					spweb.Properties["__AppPurchaseEnabled"] = enable.ToString();
					spweb.Properties.Update();
					SPMarketplaceSettings.SendAppPurchaseDataPointValue(enable, spweb.Site.SiteSubscription != null);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1980548U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot {0} app acquisition. Error: {1}", new object[]
					{
						enable ? "enable" : "disable",
						ex
					});
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequests_UpdateAppAcquisitionSettingFailed", new object[] { enable }), ex);
				}
			}
		}

		// Token: 0x060125F7 RID: 75255 RVA: 0x0070D100 File Offset: 0x0070B300
		internal static void SendAppPurchaseDataPointValue(bool enablePurchase, bool isTenantScoped)
		{
			if (enablePurchase)
			{
				if (isTenantScoped)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_APPSTOREPURCHASESENABLEDONTENANTCOUNT);
					return;
				}
				SQM.DpIncrementOne(SQMDP.DATAID_APPSTOREPURCHASESENABLEDONWEBAPPCOUNT);
				return;
			}
			else
			{
				if (isTenantScoped)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_APPSTOREPURCHASESDISABLEDONTENANTCOUNT);
					return;
				}
				SQM.DpIncrementOne(SQMDP.DATAID_APPSTOREPURCHASESDISABLEDONWEBAPPCOUNT);
				return;
			}
		}

		// Token: 0x060125F8 RID: 75256 RVA: 0x0070D138 File Offset: 0x0070B338
		private void ConfigAppRequestsList(SPWeb web)
		{
			Guid guid = new Guid("334DFC83-8655-48A1-B79D-68B7F6C63222");
			if (this.AppRequestsListFullPath == null)
			{
				if (web.Features[guid] != null)
				{
					web.Features.Remove(guid);
				}
				web.Features.Add(guid);
			}
		}

		// Token: 0x0400C1B6 RID: 49590
		private const string AppPurchaseEnabledPropertyName = "__AppPurchaseEnabled";

		// Token: 0x0400C1B7 RID: 49591
		private Guid hostSiteId = Guid.Empty;

		// Token: 0x0400C1B8 RID: 49592
		private bool? canPurchaseApps = null;

		// Token: 0x0400C1B9 RID: 49593
		private SPResourcePath appRequestsListFullPath;

		// Token: 0x0400C1BA RID: 49594
		private SPSite site;
	}
}
