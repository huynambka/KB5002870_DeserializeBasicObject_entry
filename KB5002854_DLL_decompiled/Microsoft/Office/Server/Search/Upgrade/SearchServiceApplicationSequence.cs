using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[ActionBaseType(typeof(SearchServiceApplicationAction))]
[Guid("09ED8125-234E-4526-8D9B-3AE317E3499F")]
[TargetSchemaVersion("16.0.2.0")]
[TargetUpgradableObject(typeof(SearchServiceApplication))]
internal sealed class SearchServiceApplicationSequence : SPPersistedObjectSequence
{
	public SearchServiceApplication SearchApplication => ((SPSequence)this).UpgradableObject as SearchServiceApplication;

	public override void AddNextLevelObjects()
	{
		((SPSequence)this).AddNextLevelObjects();
		SearchServiceApplication searchApplication = SearchApplication;
		SearchAdminDatabase searchAdminDatabase = searchApplication.SearchAdminDatabase;
		if ((SPPersistedObject)(object)searchAdminDatabase != (SPPersistedObject)null)
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)searchApplication, (object)searchAdminDatabase);
		}
		SearchSettingsDatabase searchSettingsDatabase = searchApplication.SearchSettingsDatabase;
		if ((SPPersistedObject)(object)searchSettingsDatabase != (SPPersistedObject)null)
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)searchApplication, (object)searchSettingsDatabase);
		}
		foreach (SearchGathererDatabase crawlStoreDatabase in GetCrawlStoreDatabases(searchApplication))
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)searchApplication, (object)crawlStoreDatabase);
		}
		foreach (SearchAnalyticsReportingDatabase analyticsReportingDatabase in GetAnalyticsReportingDatabases(searchApplication))
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)searchApplication, (object)analyticsReportingDatabase);
		}
		foreach (SearchLinksDatabase linksDatabase in GetLinksDatabases(searchApplication))
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)searchApplication, (object)linksDatabase);
		}
	}

	public override void PostUpgrade()
	{
		((SPActionSequence)this).PostUpgrade();
		try
		{
			SearchApplication.SettingsSearchApi.ReportAdminComponentState(null, Guid.Empty, null, settingsInRegistry: true);
		}
		catch (SqlException)
		{
		}
	}

	internal static List<SearchGathererDatabase> GetCrawlStoreDatabases(SearchServiceApplication searchApp)
	{
		SearchGathererDatabase upgradedCrawlStoreDatabase = searchApp.UpgradedCrawlStoreDatabase;
		bool flag = false;
		List<SearchGathererDatabase> list = new List<SearchGathererDatabase>();
		if ((SPPersistedObject)(object)searchApp.SearchAdminDatabase != (SPPersistedObject)null)
		{
			try
			{
				using SqlCommand command = new SqlCommand("SELECT CrawlStoreID FROM MSSCrawlStores");
				SqlDataReader sqlDataReader = searchApp.SearchAdminDatabase.SqlSession.ExecuteReader(command);
				try
				{
					while (sqlDataReader.Read())
					{
						Guid guid = (Guid)sqlDataReader["CrawlStoreID"];
						SearchGathererDatabase item = (SearchGathererDatabase)(object)((SPPersistedObject)searchApp).Farm.GetObject(guid);
						list.Add(item);
						if ((SPPersistedObject)(object)upgradedCrawlStoreDatabase != (SPPersistedObject)null && guid == ((SPPersistedObject)upgradedCrawlStoreDatabase).Id)
						{
							flag = true;
						}
					}
				}
				finally
				{
					sqlDataReader.Close();
				}
			}
			catch (SqlException)
			{
			}
		}
		if ((SPPersistedObject)(object)upgradedCrawlStoreDatabase != (SPPersistedObject)null && !flag)
		{
			list.Add(upgradedCrawlStoreDatabase);
		}
		return list;
	}

	internal static List<SearchAnalyticsReportingDatabase> GetAnalyticsReportingDatabases(SearchServiceApplication searchApp)
	{
		SearchAnalyticsReportingDatabase upgradedAnalyticsReportingStoreDatabase = searchApp.UpgradedAnalyticsReportingStoreDatabase;
		bool flag = false;
		List<SearchAnalyticsReportingDatabase> list = new List<SearchAnalyticsReportingDatabase>();
		if ((SPPersistedObject)(object)searchApp.SearchAdminDatabase != (SPPersistedObject)null)
		{
			try
			{
				using SqlCommand command = new SqlCommand("SELECT AnalyticsReportingStoreID FROM MSSAnalyticsReportingStores");
				SqlDataReader sqlDataReader = searchApp.SearchAdminDatabase.SqlSession.ExecuteReader(command);
				try
				{
					while (sqlDataReader.Read())
					{
						Guid guid = (Guid)sqlDataReader["AnalyticsReportingStoreID"];
						SearchAnalyticsReportingDatabase item = (SearchAnalyticsReportingDatabase)(object)((SPPersistedObject)searchApp).Farm.GetObject(guid);
						list.Add(item);
						if ((SPPersistedObject)(object)upgradedAnalyticsReportingStoreDatabase != (SPPersistedObject)null && guid == ((SPPersistedObject)upgradedAnalyticsReportingStoreDatabase).Id)
						{
							flag = true;
						}
					}
				}
				finally
				{
					sqlDataReader.Close();
				}
			}
			catch (SqlException)
			{
			}
		}
		if ((SPPersistedObject)(object)upgradedAnalyticsReportingStoreDatabase != (SPPersistedObject)null && !flag)
		{
			list.Add(upgradedAnalyticsReportingStoreDatabase);
		}
		return list;
	}

	internal static List<SearchLinksDatabase> GetLinksDatabases(SearchServiceApplication searchApp)
	{
		SearchLinksDatabase upgradedLinksStoreDatabase = searchApp.UpgradedLinksStoreDatabase;
		bool flag = false;
		List<SearchLinksDatabase> list = new List<SearchLinksDatabase>();
		if ((SPPersistedObject)(object)searchApp.SearchAdminDatabase != (SPPersistedObject)null)
		{
			try
			{
				using SqlCommand command = new SqlCommand("SELECT LinksStoreID FROM MSSLinksStores");
				SqlDataReader sqlDataReader = searchApp.SearchAdminDatabase.SqlSession.ExecuteReader(command);
				try
				{
					while (sqlDataReader.Read())
					{
						Guid guid = (Guid)sqlDataReader["LinksStoreID"];
						SearchLinksDatabase item = (SearchLinksDatabase)(object)((SPPersistedObject)searchApp).Farm.GetObject(guid);
						list.Add(item);
						if ((SPPersistedObject)(object)upgradedLinksStoreDatabase != (SPPersistedObject)null && guid == ((SPPersistedObject)upgradedLinksStoreDatabase).Id)
						{
							flag = true;
						}
					}
				}
				finally
				{
					sqlDataReader.Close();
				}
			}
			catch (SqlException)
			{
			}
		}
		if ((SPPersistedObject)(object)upgradedLinksStoreDatabase != (SPPersistedObject)null && !flag)
		{
			list.Add(upgradedLinksStoreDatabase);
		}
		return list;
	}
}
