using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

public static class LinksStoresSearchAnalyticsRefactoring
{
	internal const string LinksStoreSearchAnalyticsRefactoringActionName = "LinksStoreSearchAnalyticsRefactoring";

	private static LinksStoreInputJob GetLinksStoreInputJob(SearchServiceApplication ssa)
	{
		SearchService local = SearchService.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("LinksStoresRefactoring: Could not run LinksStores repartitioning: unable to locate SearchService");
		}
		string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.Analytics_TimerJobName), new object[1] { ((SPPersistedObject)ssa).Id });
		AnalyticsJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local).JobDefinitions).GetValue<AnalyticsJobDefinition>(text);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("LinksStoresRefactoring: Could not run LinksStores repartitioning: unable to locate SearchService");
		}
		return (LinksStoreInputJob)value.GetAnalysis(typeof(LinksStoreInputJob));
	}

	public static bool StartSearchAnalyticsRefactoring(SearchServiceApplication ssa, Guid newSearchTopologyId, LinksStore[] oldStores, LinksStore[] newStores, bool pauseSSA = false)
	{
		SearchAnalyticsSettings searchAnalyticsSettings = new SearchAnalyticsSettings(ssa);
		LinksStoreInputJob linksStoreInputJob = GetLinksStoreInputJob(ssa);
		DateTime pauseStarted = DateTime.UtcNow - TimeSpan.FromMinutes(1.0);
		bool isLsiDisabled = true;
		try
		{
			if (searchAnalyticsSettings.LinksStoreRepartitioningInProgress == SearchAnalyticsRepartitioningStage.Aborting)
			{
				throw new InvalidOperationException("LinksStoresRefactoring: Could not run Links Stores repartitioning while it is being aborted.");
			}
			ULS.SendTraceTag(18618183u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Refactoring search analytics.", ((SPPersistedObject)ssa).Name);
			if (pauseSSA)
			{
				LinksStoresRefactoring.PauseSsa(ssa, searchAnalyticsSettings, linksStoreInputJob, ref pauseStarted, ref isLsiDisabled);
			}
			if (searchAnalyticsSettings.LinksStoreRepartitioningInProgress != SearchAnalyticsRepartitioningStage.Completing && searchAnalyticsSettings.LinksStoreRepartitioningInProgress != SearchAnalyticsRepartitioningStage.Completed)
			{
				ssa = (SearchServiceApplication)((SPPersistedObject)ssa).Clone();
				if (searchAnalyticsSettings.LinksStoreRepartitioningInProgress != SearchAnalyticsRepartitioningStage.Running)
				{
					StartSearchAnalyticsRepartitioning(ssa, newSearchTopologyId, oldStores, newStores, searchAnalyticsSettings);
				}
				else
				{
					ResumeSearchAnalyticsRepartitioning(ssa, newSearchTopologyId, oldStores, newStores, searchAnalyticsSettings);
				}
			}
		}
		catch (LinksStoresRefactoring.LinksStoresRefactoringAbortedException)
		{
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(18681921u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: caught exception in StartSearchAnalyticsRefactoring: {0}", ex2.ToString());
			throw;
		}
		return isLsiDisabled;
	}

	public static bool IsSearchAnalyticsRefactoringComplete(SearchServiceApplication ssa, Guid searchTopologyId)
	{
		TopologyActivationActionCollection topologyActivationActionCollection = new TopologyActivationActionCollection(ssa, searchTopologyId);
		topologyActivationActionCollection.EnsureRefresh();
		if (topologyActivationActionCollection.TryGetValue("LinksStoreSearchAnalyticsRefactoring", out var value))
		{
			List<string> list = new List<string>();
			list.Add(ssa.AdminComponent.ServerName);
			List<string> serverNames = list;
			LinksStoresRefactoringDispatcher linksStoresRefactoringDispatcher = new LinksStoresRefactoringDispatcher(ssa, value, serverNames);
			linksStoresRefactoringDispatcher.Update();
			return linksStoresRefactoringDispatcher.IsCompleted;
		}
		throw new Exception(string.Format(CultureInfo.InvariantCulture, "No such TopologyActivationAction with name {0}: {1}LinksStoreSearchAnalyticsRefactoring", new object[1] { searchTopologyId }));
	}

	internal static IRefactoringDispatcher CreateLinksStoreTasksDispatcher(SearchServiceApplication ssa, SearchAnalyticsSettings saSettings, LinksStore[] oldStores, LinksStore[] newStores, TopologyActivationActionCollection actions, LinksStoresRefactoring.LinksStoreTaskMode mode)
	{
		TopologyActivationAction topologyActivationAction = actions.EnsureAction("LinksStoreSearchAnalyticsRefactoring");
		List<LinksStoresRefactoring.LinksStoreMoveTaskInfo> linksStoreMoveTasks = LinksStoresRefactoring.GetLinksStoreMoveTasks(oldStores, newStores, mode, null, saSettings, ssa);
		EnsureLinksStoreSearchAnalyticsTasksSet(ssa, saSettings, topologyActivationAction, mode, linksStoreMoveTasks, oldStores, newStores);
		Parallel.ForEach(ssa.LinksStores, delegate(LinksStore store)
		{
			CreateSearchAlertsIndexOnPartitionBucket(store.Database.SqlSession);
			ULS.SendTraceTag(18681922u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Created index on partition bucket for SearchAlertsDocumentInfo in Links Store {0}", store.Name);
		});
		topologyActivationAction.Start();
		List<string> list = new List<string>();
		int num = 1;
		while (ssa.AdminComponent.ServerName == null)
		{
			if (num > 5)
			{
				throw new InvalidOperationException("LinksStoresRefactoring: Could not find ServerName for AdminComponent.");
			}
			ULS.SendTraceTag(18618184u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Could not find name of AdminComponent, attempt {0}. Retrying.", num);
			Thread.Sleep(TimeSpan.FromSeconds(10.0));
			num++;
			ssa = (SearchServiceApplication)((SPPersistedObject)ssa).Clone();
		}
		list.Add(ssa.AdminComponent.ServerName);
		return new LinksStoresRefactoringDispatcher(ssa, topologyActivationAction, list);
	}

	public static void CompleteSearchAnalyticsRefactoring(SearchServiceApplication ssa, LinksStore[] oldStores, LinksStore[] newStores, bool isLsiDisabled, bool pauseSSA = false)
	{
		try
		{
			SearchAnalyticsSettings searchAnalyticsSettings = new SearchAnalyticsSettings(ssa);
			searchAnalyticsSettings.LinksStoreRepartitioningInProgress = SearchAnalyticsRepartitioningStage.Completing;
			ULS.SendTraceTag(18618185u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStoresRefactoring: Finished copying data to all Links Stores");
			LinksStoresRefactoring.RetrySqlOperation(searchAnalyticsSettings, delegate
			{
				CreateSearchAnalyticsRefactoringTableIndexes(ssa, newStores);
			}, 10);
			LinksStoresRefactoring.RetrySqlOperation(searchAnalyticsSettings, delegate
			{
				CommitSearchAnalyticsRefactoring(ssa, newStores);
			}, 10);
			searchAnalyticsSettings.RemoveBackup();
			LinksStoresRefactoring.RetrySqlOperation(searchAnalyticsSettings, delegate
			{
				RemoveSearchAnalyticsRefactoringTempTables(ssa, oldStores, newStores);
			}, 10);
			LinksStoresRefactoring.RetrySqlOperation(searchAnalyticsSettings, delegate
			{
				TruncateSearchAnalyticsRefactoringOldTables(oldStores, newStores);
			}, 10);
			ULS.SendTraceTag(18618186u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStoresRefactoring: Search Analytics Links Store refactoring completed");
			ssa = (SearchServiceApplication)((SPPersistedObject)ssa).Clone();
			SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(ssa);
			searchAnalyticsApi.UpdateIncrementalTimestampsAfterRepartitioning();
			searchAnalyticsSettings.LinksStoreRepartitioningInProgress = SearchAnalyticsRepartitioningStage.Completed;
			if (!isLsiDisabled)
			{
				LinksStoreInputJob linksStoreInputJob = GetLinksStoreInputJob(ssa);
				if ((SPPersistedObject)(object)linksStoreInputJob != (SPPersistedObject)null)
				{
					linksStoreInputJob.EnableJobSchedule();
				}
			}
			if (pauseSSA)
			{
				LinksStoresRefactoring.UnpauseSsa(ssa, searchAnalyticsSettings);
			}
		}
		catch (LinksStoresRefactoring.LinksStoresRefactoringAbortedException)
		{
		}
	}

	private static void CreateSearchAnalyticsRefactoringTableIndexes(SearchServiceApplication ssa, LinksStore[] newStores)
	{
		ULS.SendTraceTag(18618187u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Recreating indexes in Links Stores, this may take a while..");
		Parallel.ForEach(ssa.LinksStores, delegate(LinksStore store)
		{
			ULS.SendTraceTag(18618188u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Finished recreating indexes in Links Store {0}", store.Name);
		});
	}

	private static void CommitSearchAnalyticsRefactoring(SearchServiceApplication ssa, LinksStore[] newStores)
	{
		ULS.SendTraceTag(18618189u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Renaming tables in Links Stores.");
		Parallel.ForEach(ssa.LinksStores, delegate(LinksStore store)
		{
			CommitTemporarySearchAnalyticsTables(store.Database.SqlSession);
			ULS.SendTraceTag(18618190u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Finished renaming tables in Links Store {0}", store.Name);
		});
	}

	private static void RemoveSearchAnalyticsRefactoringTempTables(SearchServiceApplication ssa, LinksStore[] oldStores, LinksStore[] newStores)
	{
		oldStores.Union(newStores, new LinksStoresRefactoring.LinksStoreComparer());
		foreach (LinksStore item in (IEnumerable<LinksStore>)ssa.LinksStores)
		{
			CleanupTemporarySearchAnalyticsTables(item.Database.SqlSession);
		}
	}

	private static void TruncateSearchAnalyticsRefactoringOldTables(LinksStore[] oldStores, LinksStore[] newStores)
	{
		IEnumerable<LinksStore> enumerable = oldStores.Except(newStores, new LinksStoresRefactoring.LinksStoreComparer());
		foreach (LinksStore item in enumerable)
		{
			TruncateSearchAnalyticsTable(item.Database.SqlSession);
			TruncateSearchAlertsTable(item.Database.SqlSession);
		}
	}

	private static void TruncateSearchAnalyticsTable(SqlSession lnkStore)
	{
		using SqlCommand sqlCommand = new SqlCommand("TRUNCATE TABLE dbo.MSSSearchAnalytics");
		sqlCommand.CommandType = CommandType.Text;
		lnkStore.ExecuteNonQuery(sqlCommand);
	}

	private static void TruncateSearchAlertsTable(SqlSession lnkStore)
	{
		using SqlCommand sqlCommand = new SqlCommand("TRUNCATE TABLE dbo.MSSSearchAlertsDocumentInfo");
		sqlCommand.CommandType = CommandType.Text;
		lnkStore.ExecuteNonQuery(sqlCommand);
	}

	private static IRefactoringDispatcher StartSearchAnalyticsRepartitioning(SearchServiceApplication ssa, Guid newSearchTopologyId, LinksStore[] oldStores, LinksStore[] newStores, SearchAnalyticsSettings saSettings)
	{
		ULS.SendTraceTag(18618191u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Performing complete refactoring of Links Stores");
		saSettings.LinksStoreRepartitioningInProgress = SearchAnalyticsRepartitioningStage.Initializing;
		saSettings.Backup();
		TopologyActivationActionCollection actions = new TopologyActivationActionCollection(ssa, newSearchTopologyId);
		LinksStoresRefactoring.CheckIfAborted(saSettings);
		IRefactoringDispatcher result = CreateLinksStoreTasksDispatcher(ssa, saSettings, oldStores, newStores, actions, LinksStoresRefactoring.LinksStoreTaskMode.SearchAnalytics);
		saSettings.LinksStoreRepartitioningInProgress = SearchAnalyticsRepartitioningStage.Running;
		return result;
	}

	private static IRefactoringDispatcher ResumeSearchAnalyticsRepartitioning(SearchServiceApplication ssa, Guid newSearchTopologyId, LinksStore[] oldStores, LinksStore[] newStores, SearchAnalyticsSettings saSettings)
	{
		ULS.SendTraceTag(18618192u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Resuming existing refactoring of Links Stores");
		LinksStoresRefactoring.CheckIfAborted(saSettings);
		TopologyActivationActionCollection actions = new TopologyActivationActionCollection(ssa, newSearchTopologyId);
		return CreateLinksStoreTasksDispatcher(ssa, saSettings, oldStores, newStores, actions, LinksStoresRefactoring.LinksStoreTaskMode.SearchAnalyticsExistingOnly);
	}

	private static void CreateTemporarySearchAnalyticsTables(SqlSession lnkStore)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_RefactoringCreateTempTables");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		lnkStore.ExecuteNonQuery(sqlCommand);
	}

	private static void CommitTemporarySearchAnalyticsTables(SqlSession lnkStore)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_RefactoringCommitTempTables");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		lnkStore.ExecuteNonQuery(sqlCommand);
	}

	private static void CleanupTemporarySearchAnalyticsTables(SqlSession lnkStore)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_RefactoringCleanupBackupTables");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		lnkStore.ExecuteNonQuery(sqlCommand);
	}

	internal static void RollbackTemporarySearchAnalyticsTables(SqlSession lnkStore)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_RefactoringRollbackTempTables");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		lnkStore.ExecuteNonQuery(sqlCommand);
	}

	internal static void CreateSearchAlertsIndexOnPartitionBucket(SqlSession lnkStore)
	{
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\nIF NOT EXISTS (SELECT * FROM sys.indexes \r\nWHERE object_id = OBJECT_ID(N'dbo.MSSSearchAlertsDocumentInfo') AND name = N'IX_MSSSearchAlertsDocumentInfo_PartitionBucket')\r\nCREATE INDEX IX_MSSSearchAlertsDocumentInfo_PartitionBucket ON [dbo].[MSSSearchAlertsDocumentInfo] (PartitionBucket)");
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = commandText;
		sqlCommand.CommandTimeout = 10;
		lnkStore.ExecuteNonQuery(sqlCommand);
	}

	private static void EnsureLinksStoreSearchAnalyticsTasksSet(SearchServiceApplication ssa, SearchAnalyticsSettings saSettings, TopologyActivationAction linksStoreAction, LinksStoresRefactoring.LinksStoreTaskMode mode, List<LinksStoresRefactoring.LinksStoreMoveTaskInfo> tasks, LinksStore[] oldStores, LinksStore[] newStores)
	{
		linksStoreAction.RefactoringTasks.EnsureRefresh();
		if (mode != LinksStoresRefactoring.LinksStoreTaskMode.SearchAnalyticsExistingOnly && linksStoreAction.Finished)
		{
			throw new InvalidOperationException("LinksStoresRefactoring: Could not run Links Stores repartitioning with an already completed RepartitioningID");
		}
		if (mode == LinksStoresRefactoring.LinksStoreTaskMode.SearchAnalyticsExistingOnly && linksStoreAction.RefactoringTasks.Count > 0)
		{
			ULS.SendTraceTag(18618194u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: EnsureLinksStoreTasksSet: {0} existing tasks found, not creating new tasks", linksStoreAction.RefactoringTasks.Count);
			return;
		}
		IEnumerable<LinksStore> enumerable = oldStores.Union(newStores, new LinksStoresRefactoring.LinksStoreComparer());
		foreach (LinksStore item in enumerable)
		{
			CreateRowIdIntervalTasks(linksStoreAction, item, LinksStoreMoveTaskExecutor.MoveTaskType.SearchAnalytics, 1000000L, isShortIdField: false);
			CreateRowIdIntervalTasks(linksStoreAction, item, LinksStoreMoveTaskExecutor.MoveTaskType.SearchAlerts, 1L, isShortIdField: true);
		}
		if (mode == LinksStoresRefactoring.LinksStoreTaskMode.SearchAnalyticsExistingOnly)
		{
			ULS.SendTraceTag(18618193u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: CreateLinksStoreTasksDispatcher: Search analytics refactoring already running, not re-creating temp tables");
		}
		else
		{
			foreach (LinksStoresRefactoring.LinksStoreMoveTaskInfo task in tasks)
			{
				saSettings.UpdatePartition((short)task.bucketId, task.toLinksStoreId);
			}
			foreach (LinksStore item2 in (IEnumerable<LinksStore>)ssa.LinksStores)
			{
				CreateTemporarySearchAnalyticsTables(item2.Database.SqlSession);
			}
		}
		linksStoreAction.RefactoringTasks.ForceRefresh();
	}

	private static void CreateRowIdIntervalTasks(TopologyActivationAction linksStoreAction, LinksStore store, LinksStoreMoveTaskExecutor.MoveTaskType type, long batchSize, bool isShortIdField)
	{
		ULS.SendTraceTag(18681923u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: CreateRowIdIntervalTasks for LinksStore {0} for type {1} with batchSize {2}", store.Name, type.ToString(), batchSize);
		long rowIdFirst = 0L;
		long rowIdLast = 0L;
		if (!SearchAnalyticsApi.GetLinksDbRowIdRangeForTaskType(store.Database.SqlSession, type, ref rowIdFirst, ref rowIdLast, isShortIdField))
		{
			ULS.SendTraceTag(18618196u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: CreateRowIdIntervalTasks: {0} DB {1} is empty, skipping", type.ToString(), store.Name);
			return;
		}
		ULS.SendTraceTag(18618197u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: CreateRowIdIntervalTasks: {0} DB {1} has rows {2} to {3}", type.ToString(), store.Name, rowIdFirst, rowIdLast);
		while (rowIdFirst <= rowIdLast)
		{
			long num = Math.Min(rowIdFirst + batchSize - 1, rowIdLast);
			ULS.SendTraceTag(18618198u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: CreateRowIdIntervalTasks: batching {0} DB {1} rows {2} to {3}", type.ToString(), store.Name, rowIdFirst, num);
			List<int> list = new List<int>();
			list.Add((int)type);
			List<int> parts = list;
			linksStoreAction.RefactoringTasks.Create(RefactoringTaskType.LinksStoreSearchAnalyticsMove, store.Id, store.Id, rowIdFirst, num, parts);
			rowIdFirst = num + 1;
		}
	}
}
