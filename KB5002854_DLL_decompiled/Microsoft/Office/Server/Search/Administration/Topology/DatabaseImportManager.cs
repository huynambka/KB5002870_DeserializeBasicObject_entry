using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class DatabaseImportManager
{
	private readonly SearchServiceApplication searchServiceApplication;

	private readonly SearchDatabaseTopologySettings searchDatabaseTopologySettings;

	internal DatabaseImportManager(SearchServiceApplication searchServiceApplication, SearchDatabaseTopologySettings searchDatabaseTopologySettings)
	{
		this.searchServiceApplication = searchServiceApplication;
		this.searchDatabaseTopologySettings = searchDatabaseTopologySettings;
	}

	internal void ValidatePreConditions()
	{
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchServiceApplication.LinksStores)
		{
			LinksStore store = item;
			if (!searchDatabaseTopologySettings.LinkDatabaseSettingsList.Any((DatabaseSettings databaseSettings) => IsSameDatabase((SPDatabase)(object)store.Database, databaseSettings)) && SearchAnalyticsApi.IsSearchAnalyticsPartitionInUse(item.SearchApplication, item.Id))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LinksStoreIsInUseBySearchAnalytics), new object[2] { item.Name, item.Id }));
			}
		}
	}

	internal void ImportDatabases()
	{
		ValidateConfiguration();
		CreateAdminDatabase(searchDatabaseTopologySettings.AdminSearchDatabaseSettings);
		CreateSearchSettingsDatabase(searchDatabaseTopologySettings.SearchSettingsDatabaseSettings);
		IEnumerable<SearchDatabase> searchDatabases = searchServiceApplication.LinksStores.Select((LinksStore databases) => databases.Database);
		CreateDatabases(searchDatabases, searchDatabaseTopologySettings.LinkDatabaseSettingsList, DatabaseType.Link);
		DeleteLinkStore(searchServiceApplication.LinksStores, searchDatabaseTopologySettings.LinkDatabaseSettingsList);
		IEnumerable<SearchDatabase> searchDatabases2 = searchServiceApplication.AnalyticsReportingStores.Select((AnalyticsReportingStore databases) => databases.Database);
		CreateDatabases(searchDatabases2, searchDatabaseTopologySettings.AnalyticsReportingDatabaseSettingsList, DatabaseType.AnalyticsReporting);
		DeleteAnalyticsStore(searchServiceApplication.AnalyticsReportingStores, searchDatabaseTopologySettings.AnalyticsReportingDatabaseSettingsList);
		IEnumerable<SearchDatabase> searchDatabases3 = searchServiceApplication.CrawlStores.Select((CrawlStore databases) => databases.Database);
		CreateDatabases(searchDatabases3, searchDatabaseTopologySettings.CrawlDatabaseSettingsList, DatabaseType.Crawl);
		DeleteCrawlStore(searchServiceApplication.CrawlStores, searchDatabaseTopologySettings.CrawlDatabaseSettingsList);
	}

	private static bool IsSameDatabase(SPDatabase database, DatabaseSettings databaseSettings)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(database.DatabaseConnectionString);
		if (string.Equals(sqlConnectionStringBuilder.DataSource, databaseSettings.Server, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(sqlConnectionStringBuilder.InitialCatalog, databaseSettings.Name, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static void DeleteCrawlStore(IEnumerable<CrawlStore> crawlStoreCollection, IEnumerable<DatabaseSettings> databaseSettingsList)
	{
		foreach (CrawlStore item in crawlStoreCollection)
		{
			CrawlStore store = item;
			if (!databaseSettingsList.Any((DatabaseSettings databaseSettings) => IsSameDatabase((SPDatabase)(object)store.Database, databaseSettings)))
			{
				item.Delete();
			}
		}
	}

	private static void DeleteAnalyticsStore(IEnumerable<AnalyticsReportingStore> analyticsReportingStoreCollection, IEnumerable<DatabaseSettings> databaseSettingsList)
	{
		foreach (AnalyticsReportingStore item in analyticsReportingStoreCollection)
		{
			AnalyticsReportingStore store = item;
			if (!databaseSettingsList.Any((DatabaseSettings databaseSettings) => IsSameDatabase((SPDatabase)(object)store.Database, databaseSettings)))
			{
				item.Delete();
			}
		}
	}

	private static void DeleteLinkStore(IEnumerable<LinksStore> linksStoreCollection, IEnumerable<DatabaseSettings> databaseSettingsList)
	{
		foreach (LinksStore item in linksStoreCollection)
		{
			LinksStore store = item;
			if (!databaseSettingsList.Any((DatabaseSettings databaseSettings) => IsSameDatabase((SPDatabase)(object)store.Database, databaseSettings)))
			{
				item.Delete();
			}
		}
	}

	private void ValidateConfiguration()
	{
		if (searchDatabaseTopologySettings.LinkDatabaseSettingsList.Count == 0 || searchDatabaseTopologySettings.CrawlDatabaseSettingsList.Count == 0 || searchDatabaseTopologySettings.AnalyticsReportingDatabaseSettingsList.Count == 0 || searchDatabaseTopologySettings.AdminSearchDatabaseSettings == null || (SearchAdminUtils.IsSpo() && searchDatabaseTopologySettings.SearchSettingsDatabaseSettings == null))
		{
			throw new ImportTopologyException("There should be minimum one setting for each database type.");
		}
	}

	private void CreateAdminDatabase(DatabaseSettings databaseSettings)
	{
		if ((SPPersistedObject)(object)searchServiceApplication.SearchAdminDatabase == (SPPersistedObject)null)
		{
			SearchAdminDatabase searchAdminDatabase = SearchAdminDatabase.CreateInstance(((SPPersistedObject)searchServiceApplication).Farm, databaseSettings.ToDatabaseParameters());
			((SPPersistedObject)searchAdminDatabase).Update();
			((SPPersistedObject)searchAdminDatabase).Provision();
			searchServiceApplication.SearchAdminDatabase = searchAdminDatabase;
			((SPPersistedObject)searchServiceApplication).Update();
		}
		else
		{
			((SPDatabase)searchServiceApplication.SearchAdminDatabase).AddFailoverServiceInstance(databaseSettings.FailoverInstance);
			((SPPersistedObject)searchServiceApplication.SearchAdminDatabase).Update();
		}
	}

	private void CreateSearchSettingsDatabase(DatabaseSettings databaseSettings)
	{
		if (databaseSettings == null)
		{
			if ((SPPersistedObject)(object)searchServiceApplication.SearchSettingsDatabase != (SPPersistedObject)null)
			{
				((SPPersistedObject)searchServiceApplication.SearchSettingsDatabase).Unprovision();
				((SPPersistedObject)searchServiceApplication.SearchSettingsDatabase).Delete();
			}
			return;
		}
		if ((SPPersistedObject)(object)searchServiceApplication.SearchSettingsDatabase != (SPPersistedObject)null)
		{
			if (!SearchAdminUtils.IsSpo())
			{
				((SPPersistedObject)searchServiceApplication.SearchSettingsDatabase).Unprovision();
				((SPPersistedObject)searchServiceApplication.SearchSettingsDatabase).Delete();
				return;
			}
			if (IsSameDatabase((SPDatabase)(object)searchServiceApplication.SearchSettingsDatabase, databaseSettings))
			{
				((SPDatabase)searchServiceApplication.SearchSettingsDatabase).AddFailoverServiceInstance(databaseSettings.FailoverInstance);
				((SPPersistedObject)searchServiceApplication.SearchSettingsDatabase).Update();
				return;
			}
			((SPPersistedObject)searchServiceApplication.SearchSettingsDatabase).Unprovision();
			((SPPersistedObject)searchServiceApplication.SearchSettingsDatabase).Delete();
		}
		SearchSettingsDatabase searchSettingsDatabase = SearchSettingsDatabase.CreateInstance(((SPPersistedObject)searchServiceApplication).Farm, databaseSettings.ToDatabaseParameters());
		((SPPersistedObject)searchSettingsDatabase).Provision();
		((SPPersistedObject)searchSettingsDatabase).Update();
		searchSettingsDatabase.SynchronizeAccessRules(searchServiceApplication);
		searchServiceApplication.SearchSettingsDatabase = searchSettingsDatabase;
	}

	private void CreateDatabases(IEnumerable<SearchDatabase> searchDatabases, IEnumerable<DatabaseSettings> databaseSettingsList, DatabaseType databaseType)
	{
		foreach (DatabaseSettings databaseSettings in databaseSettingsList)
		{
			DatabaseSettings settings = databaseSettings;
			SearchDatabase searchDatabase = searchDatabases.FirstOrDefault((SearchDatabase database) => IsSameDatabase((SPDatabase)(object)database, settings));
			if ((SPPersistedObject)(object)searchDatabase == (SPPersistedObject)null)
			{
				if (DatabaseType.Crawl == databaseType)
				{
					searchServiceApplication.CrawlStores.Create(databaseSettings.ToDatabaseParameters());
				}
				else if (DatabaseType.Link == databaseType)
				{
					searchServiceApplication.LinksStores.Create(databaseSettings.ToDatabaseParameters());
				}
				else if (DatabaseType.AnalyticsReporting == databaseType)
				{
					searchServiceApplication.AnalyticsReportingStores.Create(databaseSettings.ToDatabaseParameters());
				}
			}
			else
			{
				((SPDatabase)searchDatabase).AddFailoverServiceInstance(databaseSettings.FailoverInstance);
				((SPPersistedObject)searchDatabase).Update();
			}
		}
	}
}
