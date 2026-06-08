using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[ActionBaseType(typeof(SearchAdminDatabaseAction))]
[BackwardsCompatibleAdminComponentSchemaVersion("15.0.223.0")]
[BackwardsCompatibleCrawlComponentSchemaVersion("15.0.223.0")]
[BackwardsCompatibleQueryComponentSchemaVersion("15.0.223.0")]
[BackwardsCompatibleSchemaVersion("15.0.223.0")]
[Guid("A93AE1C8-B85A-45D4-913B-7A68CEEE03B8")]
[Phase(0)]
[TargetSchemaVersion("16.0.160.0")]
[TargetUpgradableObject(typeof(SearchAdminDatabase))]
internal sealed class SearchAdminDatabaseSequence : SearchDatabaseSequence
{
	internal const string EnableClassificationContextInAdminDB = "16.0.105.0";

	internal override DatabaseManager DatabaseManager => new ApplicationAdminDatabaseManager(base.SqlSession);

	internal override string SearchDatabaseVersionIdString => "SearchAdminDatabaseVersionId";

	public override void PostUpgrade()
	{
		InitializeAnalyticsReportingDB();
		base.SearchApplication.UpdateAccessRulesForDatabases();
		base.PostUpgrade();
	}

	protected override SearchServiceApplication GetSearchApp()
	{
		((SPDelegate)this).Log.DebugTag(2474510u, string.Format(CultureInfo.InvariantCulture, "Find the parent search application of this database {0}.", new object[1] { base.SearchDatabase.FullName }));
		SearchService service = SearchService.GetService(((SPPersistedObject)base.SearchDatabase).Farm);
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)service.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if (!((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null) && (SPPersistedObject)(object)searchServiceApplication.SearchAdminDatabase == (SPPersistedObject)(object)base.SearchDatabase)
			{
				((SPDelegate)this).Log.DebugTag(2474511u, string.Format(CultureInfo.InvariantCulture, "Found parent search application '{0}' for SearchAdminDatabase.", new object[1] { ((SPPersistedObject)searchServiceApplication).Name }));
				return searchServiceApplication;
			}
		}
		((SPDelegate)this).Log.DebugTag(2474512u, "There's no parent search application.");
		return null;
	}

	private void InitializeAnalyticsReportingDB()
	{
		SearchServiceApplication searchServiceApplication = base.SearchApplication;
		if ((SPPersistedObject)(object)searchServiceApplication.UpgradedAnalyticsReportingStoreDatabase != (SPPersistedObject)null)
		{
			searchServiceApplication.AnalyticsReportingStores.Register(searchServiceApplication.UpgradedAnalyticsReportingStoreDatabase);
		}
	}

	private Role GetOldRole(string serverName)
	{
		SearchServiceInstance searchServiceInstance = GetSearchServiceInstance(serverName);
		if ((SPPersistedObject)(object)searchServiceInstance != (SPPersistedObject)null)
		{
			return searchServiceInstance.Role;
		}
		return Role.None;
	}

	private SPFarm FarmToCopyTopologyFrom()
	{
		return SPFarm.Local;
	}

	private SearchServiceInstance GetSearchServiceInstance(string serverName)
	{
		SPFarm val = FarmToCopyTopologyFrom();
		SearchServiceInstance searchServiceInstance = null;
		if (!string.IsNullOrEmpty(serverName) && (SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)val.Servers).GetValue<SPServer>(serverName);
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				searchServiceInstance = ((SPPersistedObjectCollection<SPServiceInstance>)(object)value.ServiceInstances).GetValue<SearchServiceInstance>();
				if ((SPPersistedObject)(object)searchServiceInstance != (SPPersistedObject)null)
				{
					searchServiceInstance = ((SPPersistedObject)searchServiceInstance).Clone() as SearchServiceInstance;
				}
			}
		}
		return searchServiceInstance;
	}

	private Guid GetServerId(string serverName)
	{
		SPFarm val = FarmToCopyTopologyFrom();
		SPServer val2 = null;
		if (!string.IsNullOrEmpty(serverName) && (SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			val2 = ((SPPersistedObjectCollection<SPServer>)(object)val.Servers).GetValue<SPServer>(serverName);
		}
		if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
		{
			return Guid.Empty;
		}
		return ((SPPersistedObject)val2).Id;
	}

	private string GetIndexer()
	{
		return null;
	}

	private string GetAdminServer()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		SPWebService administrationService = SPWebService.AdministrationService;
		if ((SPPersistedObject)(object)administrationService != (SPPersistedObject)null)
		{
			foreach (SPWebServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)administrationService).Instances)
			{
				SPWebServiceInstance val = item;
				if ((int)((SPPersistedObject)val).Status == 0 && (SPPersistedObject)(object)((SPServiceInstance)val).Server != (SPPersistedObject)null && (int)((SPServiceInstance)val).Server.Role != 1 && (int)((SPServiceInstance)val).Server.Role != 10 && (SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPServiceInstance)val).Server.ServiceInstances).GetValue<SearchServiceInstance>() != (SPPersistedObject)null)
				{
					return ((SPPersistedObject)((SPServiceInstance)val).Server).Name;
				}
			}
		}
		foreach (SPServer item2 in (SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)
		{
			if ((int)item2.Role != 1 && (int)item2.Role != 10 && (SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceInstance>)(object)item2.ServiceInstances).GetValue<SearchServiceInstance>() != (SPPersistedObject)null)
			{
				return ((SPPersistedObject)item2).Name;
			}
		}
		return null;
	}
}
