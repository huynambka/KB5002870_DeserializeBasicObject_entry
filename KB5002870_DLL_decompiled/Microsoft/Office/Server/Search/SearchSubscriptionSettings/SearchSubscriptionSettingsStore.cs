using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.Office.Server.Search.SearchSettings;
using Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM.SearchSubscriptionSettings;
using Microsoft.Office.Server.Search.SearchSettings.Utilities;
using Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.SearchSubscriptionSettings;

public class SearchSubscriptionSettingsStore : ISearchSubscriptionSettingsOperations, ITenantIndexOperations
{
	private static readonly Guid SystemTenantSettingsKillSwitch = new Guid("a7d387c5-da9a-46df-9ce9-aa504cfeebe9");

	private static readonly string[] SystemTenants = new string[2] { "72f988bf-86f1-41af-91ab-2d7cd011db47", "f686d426-8d16-42db-81b7-ab578e110ccd" };

	private static readonly string RealmIdKey = "MS.SP.AuthRealm";

	private readonly Guid ssaId = Guid.Empty;

	public SearchSubscriptionSettingsStore()
	{
		SearchService service = SearchService.Service;
		if ((SPPersistedObject)(object)service != (SPPersistedObject)null)
		{
			foreach (SearchServiceApplication searchServiceApplication in service.SearchServiceApplications)
			{
				if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
				{
					ssaId = ((SPPersistedObject)searchServiceApplication).Id;
				}
			}
		}
		if (ssaId == Guid.Empty)
		{
			throw new ArgumentException("SSA Id is empty.");
		}
	}

	public SearchSubscriptionSettingsStore(Guid ssaId)
	{
		this.ssaId = ssaId;
		if (ssaId == Guid.Empty)
		{
			throw new ArgumentException("SSA Id is empty.");
		}
	}

	public IDictionary<string, object> GetSettings(Guid tenantId)
	{
		if (!SPKillSwitch.IsActivated(SystemTenantSettingsKillSwitch, "2017-04-20", "FASTSBC_SystemTenantSubscriptionSettings_KillSwitch") && SystemTenants.Contains(tenantId.ToString()))
		{
			ULS.SendTraceTag(22828164u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetSettings for SystemTenant {0}", tenantId);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(RealmIdKey, tenantId.ToString());
			return dictionary;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		IDictionary<string, object> dictionary2 = null;
		try
		{
			using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
			dictionary2 = searchSubscriptionSettingsAccessor.GetSettings(tenantId);
			return dictionary2;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(23163463u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchSubscriptionSettingsAccessor failed to get settings: {0}.", ex);
			dictionary2 = null;
			return dictionary2;
		}
		finally
		{
			ULS.SendTraceTag(21844060u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetSettings for tenant {0} returned {1} properties in {2} ms", tenantId, dictionary2?.Count ?? 0, stopwatch.ElapsedMilliseconds);
		}
	}

	public void AddSearchSubscriptionSettings(Guid tenantId, IDictionary<string, object> settings)
	{
		if (!settings.TryGetValue(RealmIdKey, out var value))
		{
			throw new ObjectNotFoundException("RealmId");
		}
		Guid guid = new Guid(value.ToString());
		if (guid == Guid.Empty)
		{
			throw new InvalidManagedPropertyValue("RealmId");
		}
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.AddSearchSubscriptionSettings(tenantId, settings, guid);
	}

	public void RemoveSearchSubscriptionSettings(Guid tenantId, bool forceRemove = false)
	{
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.RemoveSearchSubscriptionSettings(tenantId, forceRemove);
	}

	public SearchSubscriptionSettingsConfigurationSettings ExportSearchSubscriptionSettings(SearchObjectOwner owningScope)
	{
		if (owningScope == null)
		{
			throw new ArgumentNullException("owningScope");
		}
		IDictionary<string, object> settings = null;
		SearchTenantSettings searchTenantSettings = null;
		if (owningScope.Level == SearchObjectLevel.SPSiteSubscription)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchTenantSettingsImportExport))
			{
				searchTenantSettings = ExportSearchTenantSettings(owningScope.SPSiteSubscriptionId);
				settings = GetSettings(owningScope.SPSiteSubscriptionId);
				if (searchTenantSettings != null)
				{
					SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings = new SearchSubscriptionSettingsConfigurationSettings();
					searchSubscriptionSettingsConfigurationSettings.Settings = settings;
					searchSubscriptionSettingsConfigurationSettings.SearchSettings = searchTenantSettings;
					return searchSubscriptionSettingsConfigurationSettings;
				}
				SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings2 = new SearchSubscriptionSettingsConfigurationSettings();
				searchSubscriptionSettingsConfigurationSettings2.Settings = settings;
				return searchSubscriptionSettingsConfigurationSettings2;
			}
			settings = GetSettings(owningScope.SPSiteSubscriptionId);
		}
		SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings3 = new SearchSubscriptionSettingsConfigurationSettings();
		searchSubscriptionSettingsConfigurationSettings3.Settings = settings;
		return searchSubscriptionSettingsConfigurationSettings3;
	}

	public void ImportSearchSubscriptionSettings(SearchObjectOwner owningScope, SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings)
	{
		if (owningScope == null)
		{
			throw new ArgumentNullException("owningScope");
		}
		if (owningScope.Level != SearchObjectLevel.SPSiteSubscription || searchSubscriptionSettingsConfigurationSettings == null)
		{
			return;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchTenantSettingsImportExport))
		{
			SearchTenantSettings searchSettings = searchSubscriptionSettingsConfigurationSettings.SearchSettings;
			if (searchSettings != null && searchSettings.Settings != null && searchSettings.Settings.Count > 0)
			{
				ImportSearchTenantSettings(searchSettings);
				return;
			}
		}
		IDictionary<string, object> settings = searchSubscriptionSettingsConfigurationSettings.Settings;
		if (settings != null && settings.Count > 0)
		{
			AddSearchSubscriptionSettings(owningScope.SPSiteSubscriptionId, settings);
		}
	}

	public void DeleteSearchSubscriptionSettings(SearchObjectOwner owningScope)
	{
		if (owningScope == null)
		{
			throw new ArgumentNullException("owningScope");
		}
		RemoveSearchSubscriptionSettings(owningScope.SPSiteSubscriptionId);
	}

	private SearchSubscriptionSettingsAccessor GetSettingsAccessor()
	{
		if (!FlightHelper.IsAccessorEnabled<SearchSubscriptionSettingsAccessor>())
		{
			SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = new SearchSubscriptionSettingsAccessor();
			searchSubscriptionSettingsAccessor.DbSession = new Microsoft.Office.Server.Search.SearchSettings.DatabaseSession.SqlSessionWrapper(SearchServiceApplication.GetApplication(ssaId).SearchSettingsDatabaseConnectionString);
			return searchSubscriptionSettingsAccessor;
		}
		return SearchSettingsAccessor.GetSearchSettingsConfiguration<SearchSubscriptionSettingsAccessor>(new SearchServiceApplicationAccessor(SearchServiceApplication.GetApplication(ssaId)));
	}

	public IDictionary<string, object> GetSettingsByRealmId(Guid realmId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		IDictionary<string, object> dictionary = null;
		try
		{
			using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
			dictionary = searchSubscriptionSettingsAccessor.GetSettingsByRealmId(realmId);
			return dictionary;
		}
		finally
		{
			ULS.SendTraceTag(24421268u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetSettings for RealmId {0} returned {1} properties in {2} ms", realmId, dictionary?.Count ?? 0, stopwatch.ElapsedMilliseconds);
		}
	}

	public Guid GetSiteSubscriptionIdByRealmId(Guid realmId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Guid guid = Guid.Empty;
		try
		{
			using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
			guid = searchSubscriptionSettingsAccessor.GetSiteSubscriptionIdByRealmId(realmId);
			return guid;
		}
		finally
		{
			ULS.SendTraceTag(25809354u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetSiteSubscriptionIdByRealmId for RealmId {0} returned {1} in {2} ms", realmId, guid, stopwatch.ElapsedMilliseconds);
		}
	}

	public IDictionary<string, object> GetSettingsBySiteSubscriptionId(Guid siteSubscriptionId)
	{
		return GetSettings(siteSubscriptionId);
	}

	public IList<SearchTenantSettings> GetAllSearchTenantSettings(bool includeInactive = false)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		IList<SearchTenantSettings> list = null;
		try
		{
			using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
			list = searchSubscriptionSettingsAccessor.GetAllSearchTenantSettings(includeInactive);
			return list;
		}
		finally
		{
			ULS.SendTraceTag(25203488u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetAllSearchTenantSettings: includeInactive {0} returned {1} Tenants in {2} ms", includeInactive, list?.Count ?? 0, stopwatch.ElapsedMilliseconds);
		}
	}

	public SearchTenantSettings GetSearchTenantSettings(Guid siteSubscriptionId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		SearchTenantSettings searchTenantSettings = null;
		try
		{
			using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
			return searchSubscriptionSettingsAccessor.GetSearchTenantSettings(siteSubscriptionId);
		}
		finally
		{
			ULS.SendTraceTag(25203489u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetSearchTenantSettings for siteSubscriptionId {0} in {1} ms", siteSubscriptionId.ToString(), stopwatch.ElapsedMilliseconds);
		}
	}

	public SearchTenantSettings GetSearchTenantSettingsByRealmId(Guid realmId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		SearchTenantSettings searchTenantSettings = null;
		try
		{
			using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
			return searchSubscriptionSettingsAccessor.GetSearchTenantSettingsByRealmId(realmId);
		}
		finally
		{
			ULS.SendTraceTag(33662875u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetSearchTenantSettings for RealmId {0} in {1} ms", realmId.ToString(), stopwatch.ElapsedMilliseconds);
		}
	}

	public void InitializeTenant(Guid siteSubscriptionId, Guid realmId)
	{
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.InitializeTenant(siteSubscriptionId, realmId);
	}

	public void UpsertSearchTenantSettings(Guid siteSubscriptionId, IDictionary<string, object> settings)
	{
		SearchTenantSettings searchTenantSettings = GetSearchTenantSettings(siteSubscriptionId);
		Guid guid;
		if (searchTenantSettings == null)
		{
			if (!settings.TryGetValue(RealmIdKey, out var value))
			{
				throw new InvalidOperationException($"Must provide {RealmIdKey} in the property bag when inserting new SearchTenantSettings.");
			}
			guid = new Guid(value.ToString());
			if (guid == Guid.Empty)
			{
				throw new InvalidManagedPropertyValue("RealmId");
			}
		}
		else
		{
			guid = searchTenantSettings.RealmId;
		}
		settings[RealmIdKey] = guid;
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.UpsertSearchTenantSettings(siteSubscriptionId, settings, guid);
	}

	public SearchTenantSettings ExportSearchTenantSettings(Guid siteSubscriptionId)
	{
		return GetSearchTenantSettings(siteSubscriptionId);
	}

	public void SetSearchTenantActive(Guid siteSubscriptionId)
	{
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.UpdateSearchTenantActiveState(siteSubscriptionId, isActive: true);
	}

	public void SetSearchTenantInactive(Guid siteSubscriptionId)
	{
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.UpdateSearchTenantActiveState(siteSubscriptionId, isActive: false);
	}

	public void SetSearchTenantReadonly(Guid siteSubscriptionId)
	{
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.UpdateSearchTenantReadonlyState(siteSubscriptionId, isReadonly: true);
	}

	public void SetSearchTenantReadWrite(Guid siteSubscriptionId)
	{
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.UpdateSearchTenantReadonlyState(siteSubscriptionId, isReadonly: false);
	}

	public void RemoveSearchTenantSettingsProperties(Guid siteSubscriptionId, IEnumerable<string> properties)
	{
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.RemoveSettingsProperties(siteSubscriptionId, properties);
	}

	public void ImportSearchTenantSettings(SearchTenantSettings settings)
	{
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.Import(settings);
	}

	public void SetTenantRoutingSettings(Guid tenantId, TenantRoutingSettings tenantRoutingSettings, bool realmIdInsteadOfTenantId)
	{
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		searchSubscriptionSettingsAccessor.SetTenantRoutingSettings(tenantId, tenantRoutingSettings, realmIdInsteadOfTenantId);
	}

	public TenantRoutingSettings GetTenantRoutingSettings(Guid tenantId, bool realmIdInsteadOfTenantId)
	{
		using SearchSubscriptionSettingsAccessor searchSubscriptionSettingsAccessor = GetSettingsAccessor();
		return searchSubscriptionSettingsAccessor.GetTenantRoutingSettings(tenantId, realmIdInsteadOfTenantId);
	}
}
