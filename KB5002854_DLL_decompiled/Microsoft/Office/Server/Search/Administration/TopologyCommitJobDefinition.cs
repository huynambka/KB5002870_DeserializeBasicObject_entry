using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("D4A28D6D-3451-42dc-957B-5DFCADBDEC6C")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TopologyCommitJobDefinition : TopologyJobDefinitionBase
{
	private const int sleepDelay = 5000;

	private TopologySettings topologySettings;

	private TopologySettings TopologySettings
	{
		get
		{
			if (topologySettings == null)
			{
				TopologyCommitJobStatus statusObject = TopologyCommitJobStatus.GetStatusObject(base.SearchApplication);
				topologySettings = new TopologySettings(statusObject.TopologySettingsXml);
			}
			return topologySettings;
		}
	}

	public override string Description => StringResourceManager.GetString(LocStringId.TopologyCommitJob_TimerJobDescription);

	public TopologyCommitJobDefinition()
	{
	}

	private TopologyCommitJobDefinition(SearchServiceApplication application)
		: base(GetJobName(application), GetJobTitle(application), application, SearchJobDefinitionBase.GetServer(application))
	{
	}

	private static string GetJobName(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, "TopologyCommitJob-{0}", new object[1] { ((SPPersistedObject)application).Id.ToString() });
	}

	private static string GetJobTitle(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.TopologyCommitJob_TimerJobName), new object[1] { ((SPPersistedObject)application).Name });
	}

	protected override void ExecuteTopologyJob()
	{
		ULS.SendTraceTag(1684762420u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob started for SearchApplication {0}.", ((SPPersistedObject)base.SearchApplication).Name);
		TopologyCommitJobState topologyCommitJobState = TopologyCommitJobStatus.GetStatusObject(base.SearchApplication).State;
		try
		{
			if (topologyCommitJobState != TopologyCommitJobState.Running && topologyCommitJobState != TopologyCommitJobState.Canceling)
			{
				ULS.SendTraceTag(1684762421u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: State of the job is {0}. Exiting.", topologyCommitJobState.ToString());
				return;
			}
			if (topologyCommitJobState == TopologyCommitJobState.Running)
			{
				ExecuteActivate();
				topologyCommitJobState = TopologyCommitJobStatus.GetStatusObject(base.SearchApplication).State;
			}
			if (topologyCommitJobState == TopologyCommitJobState.Canceling)
			{
				ExecuteCancel();
			}
		}
		catch (Exception ex)
		{
			Exception e = ex;
			ULS.SendTraceTag(1684762422u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: exception has been thrown: {0}.", e.ToString());
			TopologyCommitJobState newState = TopologyCommitJobState.Failed;
			if (topologyCommitJobState == TopologyCommitJobState.Canceling)
			{
				newState = TopologyCommitJobState.FailedCancel;
			}
			TopologyCommitJobStatus.SetProperty(base.SearchApplication, delegate(TopologyCommitJobStatus status)
			{
				status.State = newState;
				status.FailureMessage = e.Message;
				status.ExceptionStackTrace = e.StackTrace;
			});
			throw;
		}
	}

	private void ExecuteActivate()
	{
		ProvisionServiceInstances();
		if (IsCanceled())
		{
			return;
		}
		ProvisionAdminSettings();
		if (IsCanceled())
		{
			return;
		}
		ProvisionSearchSettingsDatabase();
		if (IsCanceled())
		{
			return;
		}
		CreateCrawlStores();
		if (IsCanceled())
		{
			return;
		}
		CreateLinksStores();
		if (IsCanceled())
		{
			return;
		}
		CreateAnalyticsReportingStores();
		if (IsCanceled())
		{
			return;
		}
		ActivateCrawlTopology();
		if (IsCanceled())
		{
			return;
		}
		DeleteCrawlStores();
		if (IsCanceled())
		{
			return;
		}
		DeleteLinksStores();
		if (!IsCanceled())
		{
			DeleteAnalyticsReportingStores();
			if (!IsCanceled())
			{
				UpdateProgress(TopologyCommitJobStage.Finished, 0);
				TopologyCommitJobStatus.SetState(base.SearchApplication, TopologyCommitJobState.Finished);
			}
		}
	}

	private void ExecuteCancel()
	{
		CancelCrawlTopologyChanges();
		UpdateProgress(TopologyCommitJobStage.CancelFinished, 0);
		TopologyCommitJobStatus.SetState(base.SearchApplication, TopologyCommitJobState.Canceled);
	}

	private TopologyCommitJobStatus GetStatusObject()
	{
		return TopologyCommitJobStatus.GetStatusObject(base.SearchApplication);
	}

	internal void UpdateProgress(TopologyCommitJobStage stage, int progress)
	{
		TopologyCommitJobStatus.SetProperty(base.SearchApplication, delegate(TopologyCommitJobStatus status)
		{
			status.Stage = stage;
			status.StageProgress = progress;
		});
	}

	internal bool IsCanceled()
	{
		TopologyCommitJobStatus statusObject = GetStatusObject();
		return statusObject.State == TopologyCommitJobState.Canceling;
	}

	private void ProvisionServiceInstances()
	{
		UpdateProgress(TopologyCommitJobStage.ProvisioningServiceInstances, 0);
		SearchAdminUtils.CompleteSearchServiceInstanceProvisioning(GetServersList(TopologySettings), delegate(int progress)
		{
			UpdateProgress(TopologyCommitJobStage.ProvisioningServiceInstances, progress);
		});
		UpdateProgress(TopologyCommitJobStage.ProvisioningServiceInstances, 100);
	}

	private void ProvisionAdminSettings()
	{
		AdminTopologySettings adminTopology = TopologySettings.AdminTopology;
		UpdateProgress(TopologyCommitJobStage.InitializingAdminSettings, 0);
		if ((SPPersistedObject)(object)base.SearchApplication.SearchAdminDatabase == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684762423u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Creating admin database.");
			SearchAdminDatabase searchAdminDatabase = SearchAdminDatabase.CreateInstance(((SPPersistedObject)this).Farm, adminTopology.AdminDatabase.ToDatabaseParameters());
			((SPPersistedObject)searchAdminDatabase).Update();
			((SPPersistedObject)searchAdminDatabase).Provision();
			base.SearchApplication.SearchAdminDatabase = searchAdminDatabase;
			((SPPersistedObject)base.SearchApplication).Update();
		}
		else
		{
			((SPDatabase)base.SearchApplication.SearchAdminDatabase).AddFailoverServiceInstance(adminTopology.AdminDatabase.FailoverInstance);
			((SPPersistedObject)base.SearchApplication.SearchAdminDatabase).Update();
			ULS.SendTraceTag(1684762424u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Admin database alredy exits. Use failover server: '{0}'", (adminTopology.AdminDatabase.FailoverInstance != null) ? adminTopology.AdminDatabase.FailoverInstance : "");
		}
		UpdateProgress(TopologyCommitJobStage.InitializingAdminSettings, 50);
		if (!SearchAdminUtils.ServerNameEquals(adminTopology.AdminComponentServer, base.SearchApplication.AdminComponent.ServerName))
		{
			SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)((SPPersistedObject)this).Farm.Servers).GetValue<SPServer>(adminTopology.AdminComponentServer);
			SearchServiceInstance value2 = ((SPPersistedObjectCollection<SPServiceInstance>)(object)value.ServiceInstances).GetValue<SearchServiceInstance>();
			base.SearchApplication.SettingsSearchApi.UpdateAdminComponent(((SPPersistedObject)((SPServiceInstance)value2).Server).Name, ((SPPersistedObject)((SPServiceInstance)value2).Server).Id, value2.DefaultIndexLocation, null);
		}
		UpdateProgress(TopologyCommitJobStage.InitializingAdminSettings, 100);
	}

	private void ProvisionSearchSettingsDatabase()
	{
		SearchSettingsTopologySettings searchSettingsTopology = TopologySettings.SearchSettingsTopology;
		if (searchSettingsTopology.Database.IsValid)
		{
			UpdateProgress(TopologyCommitJobStage.InitializingSearchSettingsDatabase, 0);
			if ((SPPersistedObject)(object)base.SearchApplication.SearchSettingsDatabase == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(6317585u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Creating search settings database.");
				SearchSettingsDatabase searchSettingsDatabase = SearchSettingsDatabase.CreateInstance(((SPPersistedObject)this).Farm, searchSettingsTopology.Database.ToDatabaseParameters(), (SPDatabaseValidation)2);
				((SPPersistedObject)searchSettingsDatabase).Update();
				((SPPersistedObject)searchSettingsDatabase).Provision();
				searchSettingsDatabase.SynchronizeAccessRules(base.SearchApplication);
				base.SearchApplication.SearchSettingsDatabase = searchSettingsDatabase;
				((SPPersistedObject)base.SearchApplication).Update();
			}
			else
			{
				((SPDatabase)base.SearchApplication.SearchSettingsDatabase).AddFailoverServiceInstance(searchSettingsTopology.Database.FailoverInstance);
				((SPPersistedObject)base.SearchApplication.SearchSettingsDatabase).Update();
				ULS.SendTraceTag(6317586u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: SearchSettings database alredy exits. Use failover server: '{0}'", searchSettingsTopology.Database.FailoverInstance ?? "");
			}
			UpdateProgress(TopologyCommitJobStage.InitializingSearchSettingsDatabase, 100);
		}
	}

	private void CreateCrawlStores()
	{
		UpdateProgress(TopologyCommitJobStage.CreatingCrawlStores, 0);
		ULS.SendTraceTag(1684762674u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Creating crawl stores.");
		int num = 0;
		foreach (CrawlStoreSettings crawlStore2 in TopologySettings.CrawlTopology.CrawlStores)
		{
			CrawlStoreCollection crawlStores = base.SearchApplication.CrawlStores;
			CrawlStore crawlStore = null;
			foreach (CrawlStore item in (IEnumerable<CrawlStore>)crawlStores)
			{
				if (IsSameDatabase((SPDatabase)(object)item.Database, crawlStore2.Database))
				{
					crawlStore = item;
					break;
				}
			}
			if (crawlStore == null)
			{
				ULS.SendTraceTag(1684762675u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Creating Crawl Store {0} on {1}.", crawlStore2.Database.Name, crawlStore2.Database.Server);
				CrawlStore newCrawlStore = crawlStores.Create(crawlStore2.Database.ToDatabaseParameters());
				TopologyCommitJobStatus.SetProperty(base.SearchApplication, delegate(TopologyCommitJobStatus status)
				{
					status.CreatedCrawlStores.Add(newCrawlStore.Id);
				});
			}
			else
			{
				((SPDatabase)crawlStore.Database).AddFailoverServiceInstance(crawlStore2.Database.FailoverInstance);
				((SPPersistedObject)crawlStore.Database).Update();
				ULS.SendTraceTag(1684762676u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Crawl Store {0} already exists on server {1}. . Use failover server: '{2}'", crawlStore2.Database.Name, crawlStore2.Database.Server, (crawlStore2.Database.FailoverInstance != null) ? crawlStore2.Database.FailoverInstance : "");
			}
			num++;
			UpdateProgress(TopologyCommitJobStage.CreatingCrawlStores, 50 + num / TopologySettings.CrawlTopology.CrawlStores.Count);
			if (IsCanceled())
			{
				return;
			}
		}
		UpdateProgress(TopologyCommitJobStage.CreatingCrawlStores, 100);
	}

	private void CreateLinksStores()
	{
		UpdateProgress(TopologyCommitJobStage.CreatingLinksStores, 0);
		ULS.SendTraceTag(1835693873u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Creating links stores.");
		int num = 0;
		foreach (LinksStoreSettings linksStore2 in TopologySettings.CrawlTopology.LinksStores)
		{
			LinksStoreCollection linksStores = base.SearchApplication.LinksStores;
			LinksStore linksStore = null;
			foreach (LinksStore item in (IEnumerable<LinksStore>)linksStores)
			{
				if (IsSameDatabase((SPDatabase)(object)item.Database, linksStore2.Database))
				{
					linksStore = item;
					break;
				}
			}
			if (linksStore == null)
			{
				ULS.SendTraceTag(1835693874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Creating Links Store {0} on {1}.", linksStore2.Database.Name, linksStore2.Database.Server);
				LinksStore newLinksStore = linksStores.Create(linksStore2.Database.ToDatabaseParameters());
				TopologyCommitJobStatus.SetProperty(base.SearchApplication, delegate(TopologyCommitJobStatus status)
				{
					status.CreatedLinksStores.Add(newLinksStore.Id);
				});
			}
			else
			{
				((SPDatabase)linksStore.Database).AddFailoverServiceInstance(linksStore2.Database.FailoverInstance);
				((SPPersistedObject)linksStore.Database).Update();
				ULS.SendTraceTag(1835693875u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Links Store {0} already exists on server {1}. . Use failover server: '{2}'", linksStore2.Database.Name, linksStore2.Database.Server, (linksStore2.Database.FailoverInstance != null) ? linksStore2.Database.FailoverInstance : "");
			}
			num++;
			UpdateProgress(TopologyCommitJobStage.CreatingLinksStores, 50 + num / TopologySettings.CrawlTopology.LinksStores.Count);
			if (IsCanceled())
			{
				return;
			}
		}
		UpdateProgress(TopologyCommitJobStage.CreatingLinksStores, 100);
	}

	private void CreateAnalyticsReportingStores()
	{
		UpdateProgress(TopologyCommitJobStage.CreatingAnalyticsReportingStores, 0);
		ULS.SendTraceTag(1835693876u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Creating Analytics Reporting stores.");
		int num = 0;
		foreach (AnalyticsReportingStoreSettings analyticsReportingStore2 in TopologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores)
		{
			AnalyticsReportingStoreCollection analyticsReportingStores = base.SearchApplication.AnalyticsReportingStores;
			AnalyticsReportingStore analyticsReportingStore = null;
			foreach (AnalyticsReportingStore item in (IEnumerable<AnalyticsReportingStore>)analyticsReportingStores)
			{
				if (IsSameDatabase((SPDatabase)(object)item.Database, analyticsReportingStore2.Database))
				{
					analyticsReportingStore = item;
					break;
				}
			}
			if (analyticsReportingStore == null)
			{
				ULS.SendTraceTag(1835693877u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Creating Analytics Reporting Store {0} on {1}.", analyticsReportingStore2.Database.Name, analyticsReportingStore2.Database.Server);
				AnalyticsReportingStore newAnalyticsReportingStore = analyticsReportingStores.Create(analyticsReportingStore2.Database.ToDatabaseParameters());
				TopologyCommitJobStatus.SetProperty(base.SearchApplication, delegate(TopologyCommitJobStatus status)
				{
					status.CreatedAnalyticsReportingStores.Add(newAnalyticsReportingStore.Id);
				});
			}
			else
			{
				((SPDatabase)analyticsReportingStore.Database).AddFailoverServiceInstance(analyticsReportingStore2.Database.FailoverInstance);
				((SPPersistedObject)analyticsReportingStore.Database).Update();
				ULS.SendTraceTag(1835693878u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "TopologyCommitJob: Analytics Reporting Store {0} already exists on server {1}. . Use failover server: '{2}'", analyticsReportingStore2.Database.Name, analyticsReportingStore2.Database.Server, (analyticsReportingStore2.Database.FailoverInstance != null) ? analyticsReportingStore2.Database.FailoverInstance : "");
			}
			num++;
			UpdateProgress(TopologyCommitJobStage.CreatingLinksStores, 50 + num / TopologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores.Count);
			if (IsCanceled())
			{
				return;
			}
		}
		UpdateProgress(TopologyCommitJobStage.CreatingAnalyticsReportingStores, 100);
	}

	private void CreateCrawlTopology()
	{
		SynchronizeCrawlComponents();
	}

	private void SynchronizeCrawlComponents()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1684762681u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJob: Creating crawl components.");
		Dictionary<string, CrawlComponent> dictionary = new Dictionary<string, CrawlComponent>();
		foreach (CrawlComponent item in (IEnumerable<CrawlComponent>)base.SearchApplication.CrawlComponents)
		{
			dictionary.Add(item.ServerName, item);
		}
		CrawlTopologySettings crawlTopology = TopologySettings.CrawlTopology;
		foreach (CrawlComponentSettings crawlComponent in crawlTopology.CrawlComponents)
		{
			string serverName = crawlComponent.ServerName;
			if (dictionary.ContainsKey(serverName))
			{
				continue;
			}
			SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers).GetValue<SPServer>(serverName);
			if (!((SPPersistedObject)(object)value == (SPPersistedObject)null))
			{
				SearchServiceInstance value2 = ((SPPersistedObjectCollection<SPServiceInstance>)(object)value.ServiceInstances).GetValue<SearchServiceInstance>();
				if (!((SPPersistedObject)(object)value2 == (SPPersistedObject)null) && (int)((SPPersistedObject)value2).Status == 0)
				{
					dictionary.Add(serverName, base.SearchApplication.CrawlComponents.Create(value2, crawlComponent.IndexLocation));
				}
			}
		}
	}

	private void ActivateCrawlTopology()
	{
		UpdateProgress(TopologyCommitJobStage.ActivatingCrawlTopology, 0);
		CreateCrawlTopology();
		UpdateProgress(TopologyCommitJobStage.ActivatingCrawlTopology, 100);
	}

	private void DeleteCrawlStores()
	{
		UpdateProgress(TopologyCommitJobStage.DeletingCrawlStores, 0);
		ULS.SendTraceTag(1684762930u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJob: Deleting crawl stores (if necessary).");
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)base.SearchApplication.CrawlStores)
		{
			bool flag = false;
			foreach (CrawlStoreSettings crawlStore in TopologySettings.CrawlTopology.CrawlStores)
			{
				if (IsSameDatabase((SPDatabase)(object)item.Database, crawlStore.Database))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(1684762931u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJob: Deleting Crawl Store {0} on {1}.", ((SPPersistedObject)item.Database).Name, ((SPPersistedObject)((SPDatabase)item.Database).Server).Name);
				item.Delete();
			}
		}
		UpdateProgress(TopologyCommitJobStage.DeletingCrawlStores, 100);
	}

	private void DeleteLinksStores()
	{
		UpdateProgress(TopologyCommitJobStage.DeletingLinksStores, 0);
		ULS.SendTraceTag(1835693879u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJob: Deleting links stores (if necessary).");
		foreach (LinksStore item in (IEnumerable<LinksStore>)base.SearchApplication.LinksStores)
		{
			bool flag = false;
			foreach (LinksStoreSettings linksStore in TopologySettings.CrawlTopology.LinksStores)
			{
				if (IsSameDatabase((SPDatabase)(object)item.Database, linksStore.Database))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(1835693880u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJob: Deleting Links Store {0} on {1}.", ((SPPersistedObject)item.Database).Name, ((SPPersistedObject)((SPDatabase)item.Database).Server).Name);
				item.Delete();
			}
		}
		UpdateProgress(TopologyCommitJobStage.DeletingLinksStores, 100);
	}

	private void DeleteAnalyticsReportingStores()
	{
		UpdateProgress(TopologyCommitJobStage.DeletingAnalyticsReportingStores, 0);
		ULS.SendTraceTag(1835693881u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJob: Deleting analytics reporting stores (if necessary).");
		foreach (AnalyticsReportingStore item in (IEnumerable<AnalyticsReportingStore>)base.SearchApplication.AnalyticsReportingStores)
		{
			bool flag = false;
			foreach (AnalyticsReportingStoreSettings analyticsReportingStore in TopologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores)
			{
				if (IsSameDatabase((SPDatabase)(object)item.Database, analyticsReportingStore.Database))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(1835694128u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJob: Deleting Analytics Reporting Store {0} on {1}.", ((SPPersistedObject)item.Database).Name, ((SPPersistedObject)((SPDatabase)item.Database).Server).Name);
				item.Delete();
			}
		}
		UpdateProgress(TopologyCommitJobStage.DeletingAnalyticsReportingStores, 100);
	}

	private void CancelCrawlTopologyChanges()
	{
		UpdateProgress(TopologyCommitJobStage.CancelingCrawlTopologyChanges, 0);
		TopologyCommitJobStatus statusObject = GetStatusObject();
		UpdateProgress(TopologyCommitJobStage.CancelingCrawlTopologyChanges, 60);
		int num = 0;
		List<Guid> createdCrawlStores = statusObject.CreatedCrawlStores;
		foreach (Guid item in createdCrawlStores)
		{
			CrawlStore crawlStore;
			try
			{
				crawlStore = base.SearchApplication.CrawlStores[item];
			}
			catch (KeyNotFoundException)
			{
				crawlStore = null;
			}
			if (crawlStore != null)
			{
				ULS.SendTraceTag(1684762933u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJob: Deleting previously created Crawl Store {0} on {1}.", ((SPPersistedObject)crawlStore.Database).Name, ((SPPersistedObject)((SPDatabase)crawlStore.Database).Server).Name);
				crawlStore.Delete();
			}
			num++;
			UpdateProgress(TopologyCommitJobStage.CancelingCrawlTopologyChanges, 60 + 30 * num / createdCrawlStores.Count);
		}
		num = 0;
		List<Guid> createdLinksStores = statusObject.CreatedLinksStores;
		foreach (Guid item2 in createdLinksStores)
		{
			LinksStore linksStore;
			try
			{
				linksStore = base.SearchApplication.LinksStores[item2];
			}
			catch (KeyNotFoundException)
			{
				linksStore = null;
			}
			if (linksStore != null)
			{
				ULS.SendTraceTag(1835694129u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "TopologyCommitJob: Deleting previously created Links Store {0} on {1}.", ((SPPersistedObject)linksStore.Database).Name, ((SPPersistedObject)((SPDatabase)linksStore.Database).Server).Name);
				linksStore.Delete();
			}
			num++;
			UpdateProgress(TopologyCommitJobStage.CancelingCrawlTopologyChanges, 90 + 10 * num / createdCrawlStores.Count);
		}
		UpdateProgress(TopologyCommitJobStage.CancelingCrawlTopologyChanges, 100);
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

	private static List<SearchServiceInstance> GetServersList(TopologySettings settings)
	{
		SortedList<string, bool> sortedList = new SortedList<string, bool>();
		sortedList.Add(settings.AdminTopology.AdminComponentServer, value: true);
		foreach (CrawlComponentSettings crawlComponent in settings.CrawlTopology.CrawlComponents)
		{
			if (!sortedList.ContainsKey(crawlComponent.ServerName))
			{
				sortedList.Add(crawlComponent.ServerName, value: true);
			}
		}
		return SearchAdminUtils.GetServiceInstancesOnServers<SearchServiceInstance>((IEnumerable<string>)sortedList.Keys, StringResourceManager.GetString(LocStringId.SearchServiceInstanceDoesNotExist));
	}

	private static void StartManagerServiceInstanceProvisioning(TopologySettings settings)
	{
		SortedList<string, bool> sortedList = new SortedList<string, bool>();
		foreach (QueryPartitionSettings partition in settings.QueryTopology.Partitions)
		{
			foreach (QueryComponentSettings queryComponent in partition.QueryComponents)
			{
				if (!sortedList.ContainsKey(queryComponent.ServerName))
				{
					sortedList.Add(queryComponent.ServerName, value: true);
				}
			}
		}
		List<SearchQueryAndSiteSettingsServiceInstance> serviceInstancesOnServers = SearchAdminUtils.GetServiceInstancesOnServers<SearchQueryAndSiteSettingsServiceInstance>((IEnumerable<string>)sortedList.Keys, StringResourceManager.GetString(LocStringId.SearchWebServiceManagerServiceInstanceDoesNotExist));
		SearchAdminUtils.StartServiceInstanceProvisioning<SearchQueryAndSiteSettingsServiceInstance>((IEnumerable<SearchQueryAndSiteSettingsServiceInstance>)serviceInstancesOnServers);
	}

	private static void StartAdminWebServiceInstanceProvisioning(TopologySettings settings)
	{
		List<SearchAdminWebServiceInstance> serviceInstancesOnServers = SearchAdminUtils.GetServiceInstancesOnServers<SearchAdminWebServiceInstance>((IEnumerable<string>)new string[1] { settings.AdminTopology.AdminComponentServer }, StringResourceManager.GetString(LocStringId.SearchAdminWebServiceInstanceDoesNotExist));
		SearchAdminUtils.StartServiceInstanceProvisioning<SearchAdminWebServiceInstance>((IEnumerable<SearchAdminWebServiceInstance>)serviceInstancesOnServers);
	}

	private static TopologyCommitJobDefinition GetJob(SearchServiceApplication application)
	{
		return SearchJobDefinitionBase.GetJob<TopologyCommitJobDefinition>(GetJobName(application));
	}

	private static void EnsureJob(SearchServiceApplication application)
	{
		TopologyJobDefinitionBase.EnsureJob(application, GetJobName(application), () => new TopologyCommitJobDefinition(application));
	}

	internal static void Create(SearchServiceApplication searchApp, TopologySettings topology)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905441u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.TopologyChangeInStandaloneInstall));
		}
		topology.Validate();
		TopologyCommitJobStatus statusObject = TopologyCommitJobStatus.GetStatusObject(searchApp);
		TopologyCommitJobState topologyCommitJobState = statusObject.State;
		if (topologyCommitJobState == TopologyCommitJobState.Running || topologyCommitJobState == TopologyCommitJobState.Canceling)
		{
			string message = StringResourceManager.GetString(LocStringId.TopologyCommitJob_ActivationInProgress);
			throw new InvalidOperationException(message);
		}
		SearchAdminUtils.StartServiceInstanceProvisioning<SearchServiceInstance>((IEnumerable<SearchServiceInstance>)GetServersList(topology));
		StartManagerServiceInstanceProvisioning(topology);
		StartAdminWebServiceInstanceProvisioning(topology);
		statusObject.State = TopologyCommitJobState.Running;
		statusObject.Reset(topology);
		((SPPersistedObject)statusObject).Update();
		EnsureJob(searchApp);
	}

	internal static void Restart(SearchServiceApplication searchApp)
	{
		TopologyCommitJobStatus statusObject = TopologyCommitJobStatus.GetStatusObject(searchApp);
		TopologyCommitJobState topologyCommitJobState = statusObject.State;
		if (topologyCommitJobState != TopologyCommitJobState.Failed && topologyCommitJobState != TopologyCommitJobState.Running)
		{
			string message = StringResourceManager.GetString(LocStringId.TopologyCommitJob_CantRestart);
			throw new InvalidOperationException(message);
		}
		if (topologyCommitJobState == TopologyCommitJobState.Failed)
		{
			statusObject.State = TopologyCommitJobState.Running;
			((SPPersistedObject)statusObject).Update();
		}
		EnsureJob(searchApp);
	}

	internal static void Cancel(SearchServiceApplication searchApp)
	{
		TopologyCommitJobStatus statusObject = TopologyCommitJobStatus.GetStatusObject(searchApp);
		TopologyCommitJobState topologyCommitJobState = statusObject.State;
		if (topologyCommitJobState != TopologyCommitJobState.Canceling)
		{
			TopologyCommitJobStatus.SetState(searchApp, TopologyCommitJobState.Canceling);
		}
		EnsureJob(searchApp);
	}
}
