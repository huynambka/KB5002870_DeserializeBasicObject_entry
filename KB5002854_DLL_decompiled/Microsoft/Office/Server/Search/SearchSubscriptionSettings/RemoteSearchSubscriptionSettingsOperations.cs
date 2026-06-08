using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.SearchSubscriptionSettings;

public class RemoteSearchSubscriptionSettingsOperations : ISearchSubscriptionSettingsOperations
{
	public void AddSearchSubscriptionSettings(Guid tenantId, IDictionary<string, object> settings)
	{
		GetSearchServiceApplicationProxy().AddSearchSubscriptionSettings(tenantId, settings);
	}

	public void RemoveSearchSubscriptionSettings(Guid tenantId, bool forceRemove = false)
	{
		GetSearchServiceApplicationProxy().RemoveSearchSubscriptionSettings(tenantId, forceRemove);
	}

	public SearchSubscriptionSettingsConfigurationSettings ExportSearchSubscriptionSettings(SearchObjectOwner owningScope)
	{
		return GetSearchServiceApplicationProxy().ExportSearchSubscriptionSettings(owningScope);
	}

	public void ImportSearchSubscriptionSettings(SearchObjectOwner owningScope, SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings)
	{
		GetSearchServiceApplicationProxy().ImportSearchSubscriptionSettings(owningScope, searchSubscriptionSettingsConfigurationSettings);
	}

	public void DeleteSearchSubscriptionSettings(SearchObjectOwner owningScope)
	{
		GetSearchServiceApplicationProxy().DeleteSearchSubscriptionSettings(owningScope);
	}

	private static SearchServiceApplicationProxy GetSearchServiceApplicationProxy()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
		SPServiceApplicationProxy val2 = val.DefaultProxies.FirstOrDefault((SPServiceApplicationProxy x) => x is SearchServiceApplicationProxy);
		SearchServiceApplicationProxy searchServiceApplicationProxy = val2 as SearchServiceApplicationProxy;
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			throw new SPException(SPResource.GetString("ServiceProxyFound", new object[0]));
		}
		return searchServiceApplicationProxy;
	}

	public void UpsertSearchTenantSettings(Guid tenantId, IDictionary<string, object> settings)
	{
		GetSearchServiceApplicationProxy().UpsertSearchTenantSettings(tenantId, settings);
	}

	public void SetSearchTenantActive(Guid tenantId)
	{
		GetSearchServiceApplicationProxy().SetSearchTenantActive(tenantId);
	}

	public void SetSearchTenantInactive(Guid tenantId)
	{
		GetSearchServiceApplicationProxy().SetSearchTenantInactive(tenantId);
	}

	public void SetSearchTenantReadonly(Guid tenantId)
	{
		GetSearchServiceApplicationProxy().SetSearchTenantReadonly(tenantId);
	}

	public void SetSearchTenantReadWrite(Guid tenantId)
	{
		GetSearchServiceApplicationProxy().SetSearchTenantReadWrite(tenantId);
	}

	public void RemoveSearchTenantSettingsProperties(Guid tenantId, IEnumerable<string> properties)
	{
		GetSearchServiceApplicationProxy().RemoveSearchTenantSettingsProperties(tenantId, properties);
	}

	public void ImportSearchTenantSettings(SearchTenantSettings settings)
	{
		GetSearchServiceApplicationProxy().ImportSearchTenantSettings(settings);
	}

	public void InitializeTenant(Guid tenantId, Guid realmId)
	{
		GetSearchServiceApplicationProxy().InitializeTenant(tenantId, realmId);
	}

	public SearchTenantSettings ExportSearchTenantSettings(Guid tenantId)
	{
		return GetSearchServiceApplicationProxy().ExportSearchTenantSettings(tenantId);
	}

	public void SetTenantRoutingSettings(Guid tenantId, TenantRoutingSettings tenantRoutingSettings, bool realmIdInsteadOfTenantId)
	{
		GetSearchServiceApplicationProxy().SetTenantRoutingSettings(tenantId, tenantRoutingSettings, realmIdInsteadOfTenantId);
	}

	public TenantRoutingSettings GetTenantRoutingSettings(Guid tenantId, bool realmIdInsteadOfTenantId)
	{
		return GetSearchServiceApplicationProxy().GetTenantRoutingSettings(tenantId, realmIdInsteadOfTenantId);
	}
}
