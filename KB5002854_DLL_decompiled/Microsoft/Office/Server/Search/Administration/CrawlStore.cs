using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CrawlStore
{
	private SearchServiceApplication application;

	private Guid id;

	private string name;

	public Guid Id => id;

	internal SearchServiceApplication SearchApplication => application;

	public string Name => name;

	public SearchGathererDatabase Database
	{
		get
		{
			return (SearchGathererDatabase)(object)((SPPersistedObject)application).Farm.GetObject(id);
		}
		set
		{
			SearchObjectAccessChecker.CheckParentFarmRights(application, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
			SearchGathererDatabase database = Database;
			if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
			{
				SearchAdminUtils.ValidateDatabaseMove(SearchApplication, database, value);
			}
			application.CrawlStores.UpdateCrawlStoreId(id, ((SPPersistedObject)value).Id, Name);
			id = ((SPPersistedObject)value).Id;
		}
	}

	public string DatabaseConnectionString => ((SPDatabase)Database).DatabaseConnectionString;

	internal CrawlStore(SearchServiceApplication application, SearchApi.CrawlStoreInfo source)
	{
		this.application = application;
		SearchObjectAccessChecker.CheckParentFarmRights(this.application, SearchObjectLevel.Ssa, SearchObjectRight.Read, throwException: true);
		Refresh(source);
	}

	internal void Refresh(SearchApi.CrawlStoreInfo source)
	{
		id = source.id;
		name = source.name;
	}

	public void Delete()
	{
		SearchObjectAccessChecker.CheckParentFarmRights(application, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		Delete(deleteData: true);
	}

	internal void Delete(bool deleteData)
	{
		application.SettingsSearchApi.DeleteCrawlStore(Id);
		SearchGathererDatabase searchGathererDatabase = Database;
		if ((SPPersistedObject)(object)searchGathererDatabase != (SPPersistedObject)null)
		{
			bool flag = false;
			while (!flag)
			{
				try
				{
					if (deleteData)
					{
						((SPPersistedObject)searchGathererDatabase).Unprovision();
					}
					((SPPersistedObject)searchGathererDatabase).Delete();
					flag = true;
				}
				catch (SPUpdatedConcurrencyException)
				{
					searchGathererDatabase = (SearchGathererDatabase)((SPPersistedObject)searchGathererDatabase).Clone();
				}
				catch (SPDeletedConcurrencyException)
				{
					flag = true;
				}
			}
		}
		application.CrawlStores.ForceRefresh();
		CrawlDatabaseInfoAccessor.RefreshCrawlDatabaseInfo(application);
	}
}
