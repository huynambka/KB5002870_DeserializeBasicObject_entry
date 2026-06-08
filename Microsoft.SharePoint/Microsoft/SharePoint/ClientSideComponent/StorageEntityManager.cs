using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001047 RID: 4167
	internal class StorageEntityManager
	{
		// Token: 0x0600A919 RID: 43289 RVA: 0x00446986 File Offset: 0x00444B86
		internal StorageEntityManager(SPWeb web)
		{
			this.Web = web;
		}

		// Token: 0x0600A91A RID: 43290 RVA: 0x00446998 File Offset: 0x00444B98
		private bool ValidateWebIsRootWebOfAppCatalog()
		{
			SPCorporateCatalogUtils spcorporateCatalogUtils = new SPCorporateCatalogUtils();
			if (spcorporateCatalogUtils.IsSiteCollectionCorporateCatalogOn(this.Web) && this.Web.ID == this.Web.Site.RootWeb.ID)
			{
				return true;
			}
			using (SPSite tenantCorporateCatalogSite = spcorporateCatalogUtils.GetTenantCorporateCatalogSite(this.Web))
			{
				if (tenantCorporateCatalogSite != null && tenantCorporateCatalogSite.ID == this.Web.Site.ID && this.Web.ID == this.Web.Site.RootWeb.ID)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600A91B RID: 43291 RVA: 0x00446A5C File Offset: 0x00444C5C
		internal void SetStorageEntity(string key, string value, string description, string comments)
		{
			if (!this.ValidateWebIsRootWebOfAppCatalog())
			{
				throw new UnauthorizedAccessException();
			}
			Dictionary<string, StorageEntity> entitiesFromString = this.GetEntitiesFromString(StorageEntityManager.GetEntitiesStringFromWeb(this.Web));
			entitiesFromString[key] = new StorageEntity(value, description, comments);
			StorageEntityManager.SetEntitiesOnWeb(this.Web, entitiesFromString);
			if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideManifestCacheManagementRefactorKillSwitch, "10/25/2017", "Kill switch for client side component manifest cache management refactor."))
			{
				SPClientSideManifestCacheManager.Instance.ExpireManifestCache(this.Web.Site.SiteSubscription);
				return;
			}
			SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(this.Web.Site.SiteSubscription);
		}

		// Token: 0x0600A91C RID: 43292 RVA: 0x00446AEC File Offset: 0x00444CEC
		internal void RemoveStorageEntity(string key)
		{
			if (!this.ValidateWebIsRootWebOfAppCatalog())
			{
				throw new UnauthorizedAccessException();
			}
			Dictionary<string, StorageEntity> entitiesFromString = this.GetEntitiesFromString(StorageEntityManager.GetEntitiesStringFromWeb(this.Web));
			if (!entitiesFromString.ContainsKey(key))
			{
				throw new FileNotFoundException();
			}
			entitiesFromString.Remove(key);
			StorageEntityManager.SetEntitiesOnWeb(this.Web, entitiesFromString);
			if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideManifestCacheManagementRefactorKillSwitch, "10/25/2017", "Kill switch for client side component manifest cache management refactor."))
			{
				SPClientSideManifestCacheManager.Instance.ExpireManifestCache(this.Web.Site.SiteSubscription);
				return;
			}
			SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(this.Web.Site.SiteSubscription);
		}

		// Token: 0x0600A91D RID: 43293 RVA: 0x00446B84 File Offset: 0x00444D84
		internal StorageEntity GetStorageEntity(string key)
		{
			SPCorporateCatalogUtils spcorporateCatalogUtils = new SPCorporateCatalogUtils();
			string text;
			if (spcorporateCatalogUtils.IsSiteCollectionCorporateCatalogOn(this.Web))
			{
				if (SPClientSideCachedThirdPartyComponentProvider.GetStorageEntities(this.Web.Site.SiteSubscription, this.Web.Site.ID, out text))
				{
					Dictionary<string, StorageEntity> entitiesFromString = this.GetEntitiesFromString(text);
					if (entitiesFromString.ContainsKey(key))
					{
						return entitiesFromString[key];
					}
				}
				else
				{
					SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
					if (!SPKillSwitch.IsActivated(StorageEntityManager.elevationKillSwitch, "03/07/2018", "Elevate to read from property bag"))
					{
						spbasePermissions = SPBasePermissions.Open | SPBasePermissions.ManageWeb | SPBasePermissions.UseRemoteAPIs;
					}
					using (new SPSecurity.GrantAdditionalPermissionsInScope(spbasePermissions))
					{
						string entitiesStringFromWeb = StorageEntityManager.GetEntitiesStringFromWeb(this.Web.Site.RootWeb);
						SPClientSideCachedThirdPartyComponentProvider.SetStorageEntities(this.Web.Site.SiteSubscription, this.Web.Site.ID, entitiesStringFromWeb);
						Dictionary<string, StorageEntity> entitiesFromString2 = this.GetEntitiesFromString(entitiesStringFromWeb);
						if (entitiesFromString2.ContainsKey(key))
						{
							return entitiesFromString2[key];
						}
					}
				}
			}
			if (SPClientSideCachedThirdPartyComponentProvider.GetTenantStorageEntities(this.Web.Site.SiteSubscription, out text))
			{
				Dictionary<string, StorageEntity> entitiesFromString3 = this.GetEntitiesFromString(text);
				if (entitiesFromString3.ContainsKey(key))
				{
					return entitiesFromString3[key];
				}
			}
			else
			{
				SPBasePermissions spbasePermissions2 = SPBasePermissions.EmptyMask;
				if (!SPKillSwitch.IsActivated(StorageEntityManager.elevationKillSwitch, "03/07/2018", "Elevate to read from property bag"))
				{
					spbasePermissions2 = SPBasePermissions.Open | SPBasePermissions.ManageWeb | SPBasePermissions.UseRemoteAPIs;
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(spbasePermissions2))
				{
					using (SPSite tenantCorporateCatalogSite = spcorporateCatalogUtils.GetTenantCorporateCatalogSite(this.Web))
					{
						if (tenantCorporateCatalogSite != null)
						{
							using (SPWeb spweb = tenantCorporateCatalogSite.OpenWeb())
							{
								string entitiesStringFromWeb2 = StorageEntityManager.GetEntitiesStringFromWeb(spweb);
								SPClientSideCachedThirdPartyComponentProvider.SetTenantStorageEntities(this.Web.Site.SiteSubscription, entitiesStringFromWeb2);
								Dictionary<string, StorageEntity> entitiesFromString4 = this.GetEntitiesFromString(entitiesStringFromWeb2);
								if (entitiesFromString4.ContainsKey(key))
								{
									return entitiesFromString4[key];
								}
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600A91E RID: 43294 RVA: 0x00446DAC File Offset: 0x00444FAC
		private static string GetEntitiesStringFromWeb(SPWeb web)
		{
			return web.Properties["StorageEntitiesIndex"];
		}

		// Token: 0x0600A91F RID: 43295 RVA: 0x00446DBE File Offset: 0x00444FBE
		private static void SetEntitiesOnWeb(SPWeb web, Dictionary<string, StorageEntity> value)
		{
			web.Properties["StorageEntitiesIndex"] = JsonConvert.SerializeObject(value);
			web.Properties.Update();
		}

		// Token: 0x0600A920 RID: 43296 RVA: 0x00446DE1 File Offset: 0x00444FE1
		private Dictionary<string, StorageEntity> GetEntitiesFromString(string entitiesString)
		{
			if (string.IsNullOrEmpty(entitiesString))
			{
				return new Dictionary<string, StorageEntity>();
			}
			return JsonConvert.DeserializeObject<Dictionary<string, StorageEntity>>(entitiesString);
		}

		// Token: 0x1700334A RID: 13130
		// (get) Token: 0x0600A921 RID: 43297 RVA: 0x00446DF7 File Offset: 0x00444FF7
		// (set) Token: 0x0600A922 RID: 43298 RVA: 0x00446DFF File Offset: 0x00444FFF
		private SPWeb Web { get; set; }

		// Token: 0x0400611A RID: 24858
		private const string WebPropertyIndex = "StorageEntitiesIndex";

		// Token: 0x0400611B RID: 24859
		private static Guid elevationKillSwitch = new Guid("{DAA1A2FE-5049-45B9-A101-FA186FE3BBC4}");
	}
}
