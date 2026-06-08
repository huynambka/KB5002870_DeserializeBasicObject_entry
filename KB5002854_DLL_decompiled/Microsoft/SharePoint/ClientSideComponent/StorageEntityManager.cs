using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class StorageEntityManager
{
	private const string WebPropertyIndex = "StorageEntitiesIndex";

	private static Guid elevationKillSwitch = new Guid("{DAA1A2FE-5049-45B9-A101-FA186FE3BBC4}");

	private SPWeb Web { get; set; }

	internal StorageEntityManager(SPWeb web)
	{
		Web = web;
	}

	private bool ValidateWebIsRootWebOfAppCatalog()
	{
		SPCorporateCatalogUtils sPCorporateCatalogUtils = new SPCorporateCatalogUtils();
		if (sPCorporateCatalogUtils.IsSiteCollectionCorporateCatalogOn(Web) && Web.ID == Web.Site.RootWeb.ID)
		{
			return true;
		}
		using (SPSite sPSite = sPCorporateCatalogUtils.GetTenantCorporateCatalogSite(Web))
		{
			if (sPSite != null && sPSite.ID == Web.Site.ID && Web.ID == Web.Site.RootWeb.ID)
			{
				return true;
			}
		}
		return false;
	}

	internal void SetStorageEntity(string key, string value, string description, string comments)
	{
		if (ValidateWebIsRootWebOfAppCatalog())
		{
			Dictionary<string, StorageEntity> entitiesFromString = GetEntitiesFromString(GetEntitiesStringFromWeb(Web));
			entitiesFromString[key] = new StorageEntity(value, description, comments);
			SetEntitiesOnWeb(Web, entitiesFromString);
			if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideManifestCacheManagementRefactorKillSwitch, "10/25/2017", "Kill switch for client side component manifest cache management refactor."))
			{
				SPClientSideManifestCacheManager.Instance.ExpireManifestCache(Web.Site.SiteSubscription);
			}
			else
			{
				SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(Web.Site.SiteSubscription);
			}
			return;
		}
		throw new UnauthorizedAccessException();
	}

	internal void RemoveStorageEntity(string key)
	{
		if (ValidateWebIsRootWebOfAppCatalog())
		{
			Dictionary<string, StorageEntity> entitiesFromString = GetEntitiesFromString(GetEntitiesStringFromWeb(Web));
			if (entitiesFromString.ContainsKey(key))
			{
				entitiesFromString.Remove(key);
				SetEntitiesOnWeb(Web, entitiesFromString);
				if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideManifestCacheManagementRefactorKillSwitch, "10/25/2017", "Kill switch for client side component manifest cache management refactor."))
				{
					SPClientSideManifestCacheManager.Instance.ExpireManifestCache(Web.Site.SiteSubscription);
				}
				else
				{
					SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(Web.Site.SiteSubscription);
				}
				return;
			}
			throw new FileNotFoundException();
		}
		throw new UnauthorizedAccessException();
	}

	internal StorageEntity GetStorageEntity(string key)
	{
		SPCorporateCatalogUtils sPCorporateCatalogUtils = new SPCorporateCatalogUtils();
		string storageEntity;
		if (sPCorporateCatalogUtils.IsSiteCollectionCorporateCatalogOn(Web))
		{
			if (SPClientSideCachedThirdPartyComponentProvider.GetStorageEntities(Web.Site.SiteSubscription, Web.Site.ID, out storageEntity))
			{
				Dictionary<string, StorageEntity> entitiesFromString = GetEntitiesFromString(storageEntity);
				if (entitiesFromString.ContainsKey(key))
				{
					return entitiesFromString[key];
				}
			}
			else
			{
				SPBasePermissions permsAdded = SPBasePermissions.EmptyMask;
				if (!SPKillSwitch.IsActivated(elevationKillSwitch, "03/07/2018", "Elevate to read from property bag"))
				{
					permsAdded = SPBasePermissions.Open | SPBasePermissions.ManageWeb | SPBasePermissions.UseRemoteAPIs;
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(permsAdded))
				{
					string entitiesStringFromWeb = GetEntitiesStringFromWeb(Web.Site.RootWeb);
					SPClientSideCachedThirdPartyComponentProvider.SetStorageEntities(Web.Site.SiteSubscription, Web.Site.ID, entitiesStringFromWeb);
					Dictionary<string, StorageEntity> entitiesFromString2 = GetEntitiesFromString(entitiesStringFromWeb);
					if (entitiesFromString2.ContainsKey(key))
					{
						return entitiesFromString2[key];
					}
				}
			}
		}
		if (SPClientSideCachedThirdPartyComponentProvider.GetTenantStorageEntities(Web.Site.SiteSubscription, out storageEntity))
		{
			Dictionary<string, StorageEntity> entitiesFromString3 = GetEntitiesFromString(storageEntity);
			if (entitiesFromString3.ContainsKey(key))
			{
				return entitiesFromString3[key];
			}
		}
		else
		{
			SPBasePermissions permsAdded2 = SPBasePermissions.EmptyMask;
			if (!SPKillSwitch.IsActivated(elevationKillSwitch, "03/07/2018", "Elevate to read from property bag"))
			{
				permsAdded2 = SPBasePermissions.Open | SPBasePermissions.ManageWeb | SPBasePermissions.UseRemoteAPIs;
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(permsAdded2))
			{
				using SPSite sPSite = sPCorporateCatalogUtils.GetTenantCorporateCatalogSite(Web);
				if (sPSite != null)
				{
					using SPWeb web = sPSite.OpenWeb();
					string entitiesStringFromWeb2 = GetEntitiesStringFromWeb(web);
					SPClientSideCachedThirdPartyComponentProvider.SetTenantStorageEntities(Web.Site.SiteSubscription, entitiesStringFromWeb2);
					Dictionary<string, StorageEntity> entitiesFromString4 = GetEntitiesFromString(entitiesStringFromWeb2);
					if (entitiesFromString4.ContainsKey(key))
					{
						return entitiesFromString4[key];
					}
				}
			}
		}
		return null;
	}

	private static string GetEntitiesStringFromWeb(SPWeb web)
	{
		return web.Properties["StorageEntitiesIndex"];
	}

	private static void SetEntitiesOnWeb(SPWeb web, Dictionary<string, StorageEntity> value)
	{
		web.Properties["StorageEntitiesIndex"] = JsonConvert.SerializeObject((object)value);
		web.Properties.Update();
	}

	private Dictionary<string, StorageEntity> GetEntitiesFromString(string entitiesString)
	{
		if (string.IsNullOrEmpty(entitiesString))
		{
			return new Dictionary<string, StorageEntity>();
		}
		return JsonConvert.DeserializeObject<Dictionary<string, StorageEntity>>(entitiesString);
	}
}
