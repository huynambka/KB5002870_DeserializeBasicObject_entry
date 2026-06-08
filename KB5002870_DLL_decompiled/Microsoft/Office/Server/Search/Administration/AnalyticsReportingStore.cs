using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AnalyticsReportingStore
{
	private SearchServiceApplication application;

	private Guid id;

	private string name;

	public Guid Id => id;

	internal SearchServiceApplication SearchApplication => application;

	public string Name => name;

	public SearchAnalyticsReportingDatabase Database
	{
		get
		{
			return (SearchAnalyticsReportingDatabase)(object)((SPPersistedObject)application).Farm.GetObject(id);
		}
		set
		{
			SearchAnalyticsReportingDatabase database = Database;
			if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
			{
				SearchAdminUtils.ValidateDatabaseMove(SearchApplication, database, value);
			}
			application.AnalyticsReportingStores.UpdateAnalyticsReportingStoreId(id, ((SPPersistedObject)value).Id, Name);
			id = ((SPPersistedObject)value).Id;
		}
	}

	public string DatabaseConnectionString => ((SPDatabase)Database).DatabaseConnectionString;

	internal AnalyticsReportingStore(SearchServiceApplication application, SearchApi.AnalyticsReportingStoreInfo source)
	{
		this.application = application;
		Refresh(source);
	}

	internal void Refresh(SearchApi.AnalyticsReportingStoreInfo source)
	{
		id = source.id;
		name = source.name;
	}

	public void Delete()
	{
		Delete(deleteData: true);
	}

	internal void Delete(bool deleteData)
	{
		//IL_0073: Expected O, but got Unknown
		//IL_0125: Expected O, but got Unknown
		//IL_0160: Expected O, but got Unknown
		ULS.SendTraceTag(1671626u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsReportingStore {0] Delete start", Id);
		application.SettingsSearchApi.DeleteAnalyticsReportingStore(Id);
		SearchAnalyticsReportingDatabase searchAnalyticsReportingDatabase = Database;
		if ((SPPersistedObject)(object)searchAnalyticsReportingDatabase != (SPPersistedObject)null)
		{
			bool flag = false;
			while (!flag)
			{
				try
				{
					application.DetachDatabase(searchAnalyticsReportingDatabase);
					flag = true;
				}
				catch (SPUpdatedConcurrencyException ex)
				{
					SPUpdatedConcurrencyException ex2 = ex;
					ULS.SendTraceTag(1708483u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "AnalyticsReportingStore.Delete - SSA.DetachDatabase {0}.", ((Exception)(object)ex2).GetType());
					application = (SearchServiceApplication)(object)((SPPersistedObject)application).Farm.GetObject(((SPPersistedObject)application).Id);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1708484u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AnalyticsReportingStore.Delete - SSA.DetachDatabase Exception: '{0}'. {1}", ex3.Message, ex3.StackTrace);
					flag = true;
				}
			}
			bool flag2 = false;
			while (!flag2)
			{
				try
				{
					if (deleteData)
					{
						((SPPersistedObject)searchAnalyticsReportingDatabase).Unprovision();
					}
					((SPPersistedObject)searchAnalyticsReportingDatabase).Delete();
					flag2 = true;
				}
				catch (SPUpdatedConcurrencyException ex4)
				{
					SPUpdatedConcurrencyException ex5 = ex4;
					ULS.SendTraceTag(1671627u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "AnalyticsReportingStore.Delete {0}.", ((Exception)(object)ex5).GetType());
					searchAnalyticsReportingDatabase = (SearchAnalyticsReportingDatabase)((SPPersistedObject)searchAnalyticsReportingDatabase).Clone();
				}
				catch (SPDeletedConcurrencyException ex6)
				{
					SPDeletedConcurrencyException ex7 = ex6;
					ULS.SendTraceTag(1671628u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "AnalyticsReportingStore.Delete {0}.", ((Exception)(object)ex7).GetType());
					flag2 = true;
				}
				catch (Exception ex8)
				{
					ULS.SendTraceTag(1671629u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AnalyticsReportingStore.Delete Exception: '{0}'. {1}", ex8.Message, ex8.StackTrace);
					flag2 = true;
				}
			}
		}
		application.AnalyticsReportingStores.ForceRefresh();
		ULS.SendTraceTag(1671630u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsReportingStore.Delete end");
	}
}
