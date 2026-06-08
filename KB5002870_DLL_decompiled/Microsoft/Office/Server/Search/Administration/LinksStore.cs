using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LinksStore
{
	private SearchServiceApplication application;

	private Guid id;

	private string name;

	public Guid Id => id;

	internal SearchServiceApplication SearchApplication => application;

	public string Name => name;

	public SearchLinksDatabase Database
	{
		get
		{
			return (SearchLinksDatabase)(object)((SPPersistedObject)application).Farm.GetObject(id);
		}
		set
		{
			SearchLinksDatabase database = Database;
			if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
			{
				SearchAdminUtils.ValidateDatabaseMove(SearchApplication, database, value);
			}
			application.LinksStores.UpdateLinksStoreId(id, ((SPPersistedObject)value).Id, Name);
			id = ((SPPersistedObject)value).Id;
		}
	}

	public string DatabaseConnectionString => ((SPDatabase)Database).DatabaseConnectionString;

	internal LinksStore(SearchServiceApplication application, SearchApi.LinksStoreInfo source)
	{
		this.application = application;
		Refresh(source);
	}

	internal void Refresh(SearchApi.LinksStoreInfo source)
	{
		id = source.id;
		name = source.name;
	}

	public void Delete()
	{
		Delete(deleteData: true);
	}

	internal void Delete(bool deleteData, bool validateEmpty = true)
	{
		if (validateEmpty && QueryLogUtility.IsQLogPartitionInUse(application, Id))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LinksStoreIsInUseByQLog), new object[2] { Name, Id }));
		}
		if (validateEmpty && SearchAnalyticsApi.IsSearchAnalyticsPartitionInUse(application, Id))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LinksStoreIsInUseBySearchAnalytics), new object[2] { Name, Id }));
		}
		application.SettingsSearchApi.DeleteLinksStore(Id);
		SearchLinksDatabase searchLinksDatabase = Database;
		if ((SPPersistedObject)(object)searchLinksDatabase != (SPPersistedObject)null)
		{
			bool flag = false;
			while (!flag)
			{
				try
				{
					if (deleteData)
					{
						((SPPersistedObject)searchLinksDatabase).Unprovision();
					}
					((SPPersistedObject)searchLinksDatabase).Delete();
					flag = true;
				}
				catch (SPUpdatedConcurrencyException)
				{
					searchLinksDatabase = (SearchLinksDatabase)((SPPersistedObject)searchLinksDatabase).Clone();
				}
				catch (SPDeletedConcurrencyException)
				{
					flag = true;
				}
			}
		}
		application.LinksStores.ForceRefresh();
	}
}
