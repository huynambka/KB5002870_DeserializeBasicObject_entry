using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

public class LinksStoresRefactoring
{
	private delegate int StatisticsMethod(int[] stat, SqlSession session);

	internal enum LinksStoreTaskMode
	{
		QueryLog,
		SearchAnalytics,
		SearchAnalyticsExistingOnly
	}

	internal struct LinksStoreMoveDirection
	{
		public Guid fromLinksStoreId;

		public Guid toLinksStoreId;

		public LinksStoreMoveDirection(Guid from, Guid to)
		{
			fromLinksStoreId = from;
			toLinksStoreId = to;
		}
	}

	internal class LinksStoreMoveTaskInfo
	{
		public Guid fromLinksStoreId;

		public Guid toLinksStoreId;

		public int bucketId;

		public LinksStoreMoveTaskInfo(Guid fromLinksStoreId, Guid toLinksStoreId, int BucketId)
		{
			this.fromLinksStoreId = fromLinksStoreId;
			this.toLinksStoreId = toLinksStoreId;
			bucketId = BucketId;
		}
	}

	internal class BucketInfo
	{
		public int bucketId;

		public int stat;
	}

	private class BucketInfoComparer : IComparer<BucketInfo>
	{
		public int Compare(BucketInfo x, BucketInfo y)
		{
			if (x.stat > y.stat)
			{
				return -1;
			}
			if (x.stat < y.stat)
			{
				return 1;
			}
			return 0;
		}
	}

	internal sealed class LinksStoreComparer : IEqualityComparer<LinksStore>
	{
		public bool Equals(LinksStore l1, LinksStore l2)
		{
			return l1.Id.Equals(l2.Id);
		}

		public int GetHashCode(LinksStore l)
		{
			return l.Id.GetHashCode();
		}
	}

	internal class LinksStoresRefactoringAbortedException : Exception
	{
	}

	internal enum SearchApiMode
	{
		SetSearchAppState,
		PauseSSA,
		ResumeSSA,
		IsPausedForLinkRepartitioning
	}

	protected const string LinksStoreQLogCleanupActionName = "LinksStoreQLogCleanup";

	protected const string LinksStoreSearchAnalyticsCleanupActionName = "LinksStoreSearchAnalyticsCleanup";

	private const string AnalysisEngineAgentName = "AnalysisEngineComponent";

	private SearchServiceApplication SearchApplication;

	private SearchAnalyticsSettings SASettings;

	private void RefactorQueryLogs(SearchServiceApplication ssa, Guid newSearchTopologyId, LinksStore[] oldStores, LinksStore[] newStores)
	{
		LinksStoresQueryLogRefactoring.StartQueryLogsRefactoring(ssa, newSearchTopologyId, oldStores, newStores);
		while (!LinksStoresQueryLogRefactoring.IsQueryLogsRefactoringComplete(ssa, newSearchTopologyId))
		{
			Thread.Sleep(5000);
		}
		LinksStoresQueryLogRefactoring.CompleteQueryLogsRefactoring(ssa, oldStores, newStores);
	}

	private void RefactorSearchAnalytics(SearchServiceApplication ssa, Guid newSearchTopologyId, LinksStore[] oldStores, LinksStore[] newStores)
	{
		bool isLsiDisabled = LinksStoresSearchAnalyticsRefactoring.StartSearchAnalyticsRefactoring(ssa, newSearchTopologyId, oldStores, newStores, pauseSSA: true);
		while (!LinksStoresSearchAnalyticsRefactoring.IsSearchAnalyticsRefactoringComplete(ssa, newSearchTopologyId))
		{
			Thread.Sleep(5000);
		}
		LinksStoresSearchAnalyticsRefactoring.CompleteSearchAnalyticsRefactoring(ssa, oldStores, newStores, isLsiDisabled, pauseSSA: true);
	}

	public void RefactorLinksStores(SearchServiceApplication ssa, Guid newSearchTopologyId, LinksStore[] oldStores, LinksStore[] newStores)
	{
		try
		{
			if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("ssa");
			}
			ULS.SendTraceTag(1070033u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Refactoring links stores.", ((SPPersistedObject)ssa).Name);
			SearchApplication = ssa;
			SASettings = new SearchAnalyticsSettings(SearchApplication);
			RefactorQueryLogs(ssa, newSearchTopologyId, oldStores, newStores);
			RefactorSearchAnalytics(ssa, newSearchTopologyId, oldStores, newStores);
			ULS.SendTraceTag(1626187u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': done.", ((SPPersistedObject)ssa).Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18618179u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStoresRefactoring: Caught exception {0}", ex.ToString());
			throw;
		}
	}

	internal static void CheckIfAborted(SearchAnalyticsSettings saSettings)
	{
		saSettings.Refresh();
		if (saSettings.Aborted)
		{
			throw new LinksStoresRefactoringAbortedException();
		}
	}

	public static DataTable GetRowCounts(IEnumerable<LinksStore> refStores)
	{
		return LinksStoreRefactoringUtil.GetRowCounts(refStores);
	}

	internal static void RetrySqlOperation(SearchAnalyticsSettings saSettings, Action theFunction, int retries)
	{
		int num = 0;
		bool flag = false;
		while (!flag)
		{
			CheckIfAborted(saSettings);
			try
			{
				num++;
				theFunction();
				flag = true;
			}
			catch (SqlException ex)
			{
				if (num < retries)
				{
					ULS.SendTraceTag(18618180u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "LinksStoresRefactoring: SqlException caught while completing Links Store refactoring, attempt {0}. Exception: {1}", num, ex);
					Thread.Sleep(TimeSpan.FromMinutes(1.0));
					continue;
				}
				throw;
			}
		}
	}

	private static void WaitForSearchAnalyticsRepartitioningCompleted(IRefactoringDispatcher searchAnalyticsLinksStoreDispatcher)
	{
		while (!searchAnalyticsLinksStoreDispatcher.IsCompleted)
		{
			Thread.Sleep(1000);
			searchAnalyticsLinksStoreDispatcher.Update();
		}
	}

	private static bool CheckLsiDisabled(LinksStoreInputJob lsi, SearchServiceApplication ssa)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		bool jobScheduleDisabled = lsi.JobScheduleDisabled;
		if (!jobScheduleDisabled)
		{
			lsi.DisableJobSchedule();
		}
		if ((int)lsi.GetAnalysisInfo().State == 5)
		{
			if ((ssa.IsPaused() & 0x800) == 0)
			{
				throw new InvalidOperationException("LinksStoresRefactoring: LinksStoreInput analysis is in state EnginePaused, but SSA is not paused for LinkDBRepartitioning. Make sure SSA is not already paused when moving LinkDBs.");
			}
		}
		else
		{
			try
			{
				lsi.StopAnalysis();
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException("LinksStoresRefactoring: Unable to verify that LinksStoreInput analysis is not running now.", innerException);
			}
		}
		return jobScheduleDisabled;
	}

	internal static void PauseSsa(SearchServiceApplication ssa, SearchAnalyticsSettings saSettings, LinksStoreInputJob lsi, ref DateTime pauseStarted, ref bool isLsiDisabled)
	{
		if (AccessSearchApiWithRetries(SearchApiMode.IsPausedForLinkRepartitioning, ref ssa))
		{
			ULS.SendTraceTag(2446471u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: SSA was already paused for refactoring so continuing where we left off. Currently in stage {0}", saSettings.LinksStoreRepartitioningInProgress);
			return;
		}
		if ((SPPersistedObject)(object)lsi == (SPPersistedObject)null)
		{
			isLsiDisabled = true;
		}
		else
		{
			isLsiDisabled = CheckLsiDisabled(lsi, ssa);
		}
		AccessSearchApiWithRetries(SearchApiMode.PauseSSA, ref ssa);
		pauseStarted = DateTime.UtcNow;
	}

	internal static void UnpauseSsa(SearchServiceApplication ssa, SearchAnalyticsSettings saSettings)
	{
		if (saSettings.LinksStoreRepartitioningInProgress == SearchAnalyticsRepartitioningStage.Completed || saSettings.LinksStoreRepartitioningInProgress == SearchAnalyticsRepartitioningStage.None)
		{
			Thread.Sleep(TimeSpan.FromMinutes(1.0));
			AccessSearchApiWithRetries(SearchApiMode.ResumeSSA, ref ssa);
			saSettings.LinksStoreRepartitioningInProgress = SearchAnalyticsRepartitioningStage.None;
		}
	}

	public static DataTable GetLinksStoreTopologyActivationActions(SearchServiceApplication ssa, bool showAll)
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(new DataColumn
			{
				ColumnName = "ActionID"
			});
			dataTable.Columns.Add(new DataColumn
			{
				ColumnName = "Name"
			});
			dataTable.Columns.Add(new DataColumn
			{
				ColumnName = "TopologyID"
			});
			dataTable.Columns.Add(new DataColumn
			{
				ColumnName = "State"
			});
			dataTable.Columns.Add(new DataColumn
			{
				ColumnName = "StartedTime"
			});
			dataTable.Columns.Add(new DataColumn
			{
				ColumnName = "FinishedTime"
			});
			string text = (showAll ? "" : " AND State != 2");
			string commandText = string.Format(CultureInfo.InvariantCulture, "SELECT TOP 10000 * FROM [dbo].[MSSTopologyActivationActions] WHERE Name LIKE '%LinksStore%Refactoring'{0}", new object[1] { text });
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = commandText;
				sqlCommand.CommandTimeout = 10;
				using SqlDataReader sqlDataReader = ssa.SearchAdminDatabase.SqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					dataTable.Rows.Add((int)sqlDataReader.GetValue(0), (string)sqlDataReader.GetValue(1), sqlDataReader.GetGuid(2), (short)sqlDataReader.GetValue(3), sqlDataReader.IsDBNull(4) ? "" : sqlDataReader.GetDateTime(4).ToString(), sqlDataReader.IsDBNull(5) ? "" : sqlDataReader.GetDateTime(5).ToString());
				}
			}
			return dataTable;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18618181u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStoresRefactoring: Caught exception {0}", ex.ToString());
			throw;
		}
	}

	internal static bool AccessSearchApiWithRetries(SearchApiMode mode, ref SearchServiceApplication searchApplication)
	{
		TimeSpan timeSpan = TimeSpan.FromMinutes(15.0);
		int num = 0;
		DateTime utcNow = DateTime.UtcNow;
		while (true)
		{
			num++;
			bool flag = false;
			try
			{
				switch (mode)
				{
				case SearchApiMode.SetSearchAppState:
					if (searchApplication.BackupIsRunning || searchApplication.RestoreIsRunning)
					{
						flag = true;
						throw new InvalidOperationException("LinksStoresRefactoring: Could not run Links Stores repartitioning when system is performing backup or restore.");
					}
					if ((searchApplication.ApplicationState & 0x40) == 0)
					{
						searchApplication.SetApplicationState(SearchApplicationState.MoveLinkPartitions);
					}
					goto end_IL_0017;
				case SearchApiMode.IsPausedForLinkRepartitioning:
					return searchApplication.SearchApi.IsSystemPausedForRefactoring(64);
				case SearchApiMode.PauseSSA:
					if (searchApplication.Pause(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, SearchAdminUtils.SearchApplicationPauseReason.SAPS_PAUSE_FOR_LINK_REFACTORING))
					{
						ULS.SendTraceTag(2230473u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Successfully paused for refactoring Links Stores");
						goto end_IL_0017;
					}
					throw new InvalidOperationException("Failed to pause SSA.");
				case SearchApiMode.ResumeSSA:
					searchApplication.ResetApplicationState(SearchApplicationState.MoveLinkPartitions);
					if (searchApplication.Resume(SearchAdminUtils.SearchApplicationPauseLevel.SAPL_PAUSE_CRAWLS, SearchAdminUtils.SearchApplicationPauseReason.SAPS_PAUSE_FOR_LINK_REFACTORING))
					{
						ULS.SendTraceTag(2446472u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Successfully resumed after refactoring Links Stores");
						goto end_IL_0017;
					}
					throw new InvalidOperationException("LinksStoresRefactoring: Failed to resume SSA");
				}
			}
			catch (Exception ex)
			{
				if (flag)
				{
					throw;
				}
				string text = mode switch
				{
					SearchApiMode.SetSearchAppState => "check for backup or restore in progress", 
					SearchApiMode.ResumeSSA => "resume SSA", 
					_ => "pause SSA", 
				};
				ULS.SendTraceTag(2409678u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "LinksStoresRefactoring: failed to {0}: {1}", text, ex);
				bool flag2 = utcNow + timeSpan < DateTime.UtcNow;
				if (num >= 16 || flag2)
				{
					ULS.SendTraceTag(2409679u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "LinksStoresRefactoring: giving up attempt to {0}. Please fix problem and run refactoring again", text);
					throw;
				}
				ULS.SendTraceTag(2409680u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: will wait {0} seconds and reattempt to {1}", 60, text);
				Thread.Sleep(TimeSpan.FromSeconds(60.0));
				try
				{
					((SPPersistedObject)searchApplication).Update();
				}
				catch (SPUpdatedConcurrencyException)
				{
					searchApplication = ((SPPersistedObject)searchApplication).Clone() as SearchServiceApplication;
				}
			}
			continue;
			end_IL_0017:
			break;
		}
		return true;
	}

	public static void CancelRefactorLinksStores(SearchServiceApplication ssa, Guid cancelSearchTopologyId)
	{
		try
		{
			if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("ssa");
			}
			ULS.SendTraceTag(1070034u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "LinksStoresRefactoring: for SearchApplication '{0}': Cancel refactoring links stores.", ((SPPersistedObject)ssa).Name);
			TopologyActivationActionCollection actions = new TopologyActivationActionCollection(ssa, cancelSearchTopologyId);
			IRefactoringDispatcher refactoringDispatcher = CreateCancelLinksStoreTasksDispatcher(ssa, cancelSearchTopologyId, actions, isSearchAnalyticsMove: false);
			while (!refactoringDispatcher.IsCompleted)
			{
				Thread.Sleep(1000);
				refactoringDispatcher.Update();
			}
			SearchAnalyticsSettings searchAnalyticsSettings = new SearchAnalyticsSettings(ssa);
			if (searchAnalyticsSettings.LinksStoreRepartitioningInProgress == SearchAnalyticsRepartitioningStage.None || searchAnalyticsSettings.LinksStoreRepartitioningInProgress == SearchAnalyticsRepartitioningStage.Aborted)
			{
				throw new InvalidOperationException("LinksStoresRefactoring: refactoring of Search Analytics not currently running, not aborting");
			}
			if (searchAnalyticsSettings.LinksStoreRepartitioningInProgress == SearchAnalyticsRepartitioningStage.Initializing || searchAnalyticsSettings.LinksStoreRepartitioningInProgress == SearchAnalyticsRepartitioningStage.Running)
			{
				searchAnalyticsSettings.LinksStoreRepartitioningInProgress = SearchAnalyticsRepartitioningStage.Aborting;
				Thread.Sleep(TimeSpan.FromSeconds(10.0));
				searchAnalyticsSettings.Refresh();
				if (searchAnalyticsSettings.LinksStoreRepartitioningInProgress != SearchAnalyticsRepartitioningStage.Aborting)
				{
					throw new InvalidOperationException("LinksStoresRefactoring: Cannot abort refactoring of Search Analytics while the cmdlet is currently running");
				}
				TopologyActivationActionCollection actions2 = new TopologyActivationActionCollection(ssa, cancelSearchTopologyId);
				IRefactoringDispatcher refactoringDispatcher2 = CreateCancelLinksStoreTasksDispatcher(ssa, cancelSearchTopologyId, actions2, isSearchAnalyticsMove: true);
				ULS.SendTraceTag(2429580u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStoresRefactoring: currently executing for Search Analytics, aborting");
				while (!refactoringDispatcher2.IsCompleted)
				{
					Thread.Sleep(1000);
					refactoringDispatcher2.Update();
				}
			}
			ULS.SendTraceTag(2429581u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStoresRefactoring: Rolling back Search Analytics tables in all Links Stores");
			int num = 10;
			int num2 = 0;
			while (true)
			{
				num2++;
				try
				{
					foreach (LinksStore item in (IEnumerable<LinksStore>)ssa.LinksStores)
					{
						LinksStoresSearchAnalyticsRefactoring.RollbackTemporarySearchAnalyticsTables(item.Database.SqlSession);
					}
					searchAnalyticsSettings.RestoreBackup();
				}
				catch (SqlException ex)
				{
					if (num2 < num)
					{
						ULS.SendTraceTag(2429582u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "LinksStoresRefactoring: SqlException caught while rolling back Links Store refactoring, attempt {0}. Exception: {1}", num2, ex);
						Thread.Sleep(TimeSpan.FromMinutes(1.0));
						continue;
					}
					throw;
				}
				break;
			}
			searchAnalyticsSettings.LinksStoreRepartitioningInProgress = SearchAnalyticsRepartitioningStage.Aborted;
			ULS.SendTraceTag(2429583u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStoresRefactoring: Rollback of Search Analytics tables in all Links Stores succeeded");
			AccessSearchApiWithRetries(SearchApiMode.ResumeSSA, ref ssa);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(18618182u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStoresRefactoring: Caught exception {0}", ex2.ToString());
			throw;
		}
	}

	internal static IRefactoringDispatcher CreateCancelLinksStoreTasksDispatcher(SearchServiceApplication ssa, Guid cancelSearchTopologyId, TopologyActivationActionCollection actions, bool isSearchAnalyticsMove)
	{
		TopologyActivationAction topologyActivationAction;
		bool flag;
		TopologyActivationAction value;
		if (isSearchAnalyticsMove)
		{
			topologyActivationAction = actions.EnsureAction("LinksStoreSearchAnalyticsCleanup");
			flag = actions.TryGetValue("LinksStoreSearchAnalyticsRefactoring", out value);
		}
		else
		{
			topologyActivationAction = actions.EnsureAction("LinksStoreQLogCleanup");
			flag = actions.TryGetValue("LinksStoreQLogRefactoring", out value);
		}
		if (flag && !isSearchAnalyticsMove)
		{
			if (isSearchAnalyticsMove)
			{
				topologyActivationAction.RefactoringTasks.ForceRefresh();
			}
			else
			{
				List<LinksStoreMoveTaskInfo> list = new List<LinksStoreMoveTaskInfo>();
				foreach (RefactoringTask item2 in (IEnumerable<RefactoringTask>)value.RefactoringTasks)
				{
					if (item2.State != RefactoringTaskState.NotStarted && item2.State != RefactoringTaskState.Completed)
					{
						LinksStoreTaskScheduler.GetInvertedTask(item2, out var _, out var sourceComponentId, out var destinationComponentId);
						LinksStoreMoveTaskInfo item = new LinksStoreMoveTaskInfo(sourceComponentId, destinationComponentId, item2.Parts[0]);
						list.Add(item);
					}
				}
				LinksStoresQueryLogRefactoring.EnsureLinksStoreQueryLogTasksSet(topologyActivationAction, list);
			}
		}
		topologyActivationAction.Start();
		List<string> list2 = new List<string>();
		list2.Add(ssa.AdminComponent.ServerName);
		return new LinksStoresRefactoringDispatcher(ssa, topologyActivationAction, list2);
	}

	internal static List<LinksStoreMoveTaskInfo> GetLinksStoreMoveTasks(LinksStore[] oldStores, LinksStore[] newStores, LinksStoreTaskMode mode, QueryLogSettings queryLogSettings, SearchAnalyticsSettings saSettings, SearchServiceApplication ssa)
	{
		List<LinksStoreMoveTaskInfo> list = new List<LinksStoreMoveTaskInfo>();
		int num = 0;
		int num2 = ((mode == LinksStoreTaskMode.QueryLog) ? 4096 : 4096);
		int[] array = new int[num2];
		Array.Clear(array, 0, num2);
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		StatisticsMethod statisticsMethod = ((mode == LinksStoreTaskMode.QueryLog) ? new StatisticsMethod(GetPageImpressionStat) : new StatisticsMethod(GetSearchAnalyticsStat));
		foreach (LinksStore linksStore in oldStores)
		{
			int num3 = statisticsMethod(array, linksStore.Database.SqlSession);
			dictionary[linksStore.Id] = num3;
			num += num3;
			ULS.SendTraceTag(1626188u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: GetLinksStoreMoveTasks({0}): Store {1}, items count {2}.", GetMoveType(mode), linksStore.Id, num3);
		}
		ULS.SendTraceTag(1626189u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: GetLinksStoreMoveTasks({0}): Total bucket items {1}.", GetMoveType(mode), num);
		List<int> list2 = new List<int>();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (LinksStore linksStore2 in newStores)
		{
			if (dictionary.ContainsKey(linksStore2.Id))
			{
				list2.Add(dictionary[linksStore2.Id]);
				hashSet.Add(linksStore2.Id);
			}
			else
			{
				list2.Add(0);
			}
			ULS.SendTraceTag(2466459u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: GetLinksStoreMoveTasks({0}): Store {1} item count {2}.", GetMoveType(mode), linksStore2.Id, list2[list2.Count - 1]);
		}
		int num4 = newStores.Length;
		int num5 = num / num4 + 1;
		ULS.SendTraceTag(1626190u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: GetLinksStoreMoveTasks({0}): Average items per store {1}.", GetMoveType(mode), num5);
		ULS.SendTraceTag(1848718u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: GetLinksStoreMoveTasks({0}): Rebalance deleted stores.", GetMoveType(mode));
		foreach (LinksStore linksStore3 in oldStores)
		{
			if (hashSet.Contains(linksStore3.Id))
			{
				continue;
			}
			ULS.SendTraceTag(1626191u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: GetLinksStoreMoveTasks({0}): Store {1} is removed.", GetMoveType(mode), linksStore3.Id);
			List<BucketInfo> storeBuckets = GetStoreBuckets(linksStore3.Id, array, mode, ssa);
			foreach (BucketInfo item in storeBuckets)
			{
				AssignBucketToMinStore(linksStore3.Id, item, newStores, list2, list, mode, queryLogSettings, saSettings);
			}
		}
		ULS.SendTraceTag(1848719u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: GetLinksStoreMoveTasks({0}): Rebalance existing stores.", GetMoveType(mode));
		int num6 = 0;
		List<int> list3 = new List<int>();
		List<List<BucketInfo>> list4 = new List<List<BucketInfo>>();
		int num7 = 0;
		foreach (LinksStore linksStore4 in newStores)
		{
			List<BucketInfo> storeBuckets2 = GetStoreBuckets(linksStore4.Id, array, mode, ssa);
			list4.Add(storeBuckets2);
			int num8 = storeBuckets2.FindIndex((BucketInfo info) => info.stat == 0);
			if (num8 >= 0)
			{
				int num9 = storeBuckets2.Count - num8;
				list3.Add(num9);
				num6 += num9;
			}
			else
			{
				list3.Add(0);
			}
			if (list2[num7] > num5)
			{
				foreach (BucketInfo item2 in storeBuckets2)
				{
					if (item2.stat > 0 && list2[num7] - item2.stat >= num5)
					{
						AssignBucketToMinStore(linksStore4.Id, item2, newStores, list2, list, mode, queryLogSettings, saSettings);
						list2[num7] -= item2.stat;
					}
				}
			}
			num7++;
		}
		ULS.SendTraceTag(1848720u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: GetLinksStoreMoveTasks({0}): Rebalance empty buckets.", GetMoveType(mode));
		int num10 = num6 / num4 + 1;
		num7 = 0;
		for (int num11 = 0; num11 < newStores.Length; num11++)
		{
			_ = newStores[num11];
			if (list3[num7] > num10)
			{
				List<BucketInfo> list5 = list4[num7];
				int num12 = list5.FindIndex((BucketInfo info) => info.stat == 0);
				if (num12 >= 0)
				{
					while (list3[num7] > num10)
					{
						AssignEmptyBucket(list5[num12], newStores, list3, mode, queryLogSettings, saSettings);
						list3[num7]--;
						num12++;
					}
				}
			}
			num7++;
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (LinksStoreMoveTaskInfo item3 in list)
		{
			if (hashSet2.Contains(item3.bucketId))
			{
				ULS.SendTraceTag(1070035u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "LinksStoresRefactoring: GetLinksStoreMoveTasks: partitioning error: {0} bucket {1} moved twice.", GetMoveType(mode), item3.bucketId);
				throw new InvalidOperationException();
			}
			hashSet2.Add(item3.bucketId);
		}
		foreach (LinksStoreMoveTaskInfo item4 in list)
		{
			if (item4.fromLinksStoreId == item4.toLinksStoreId)
			{
				ULS.SendTraceTag(1070036u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "LinksStoresRefactoring: GetLinksStoreMoveTasks: {0} bucket {1} moved within the same store {2}.", GetMoveType(mode), item4.bucketId, item4.fromLinksStoreId);
				throw new InvalidOperationException();
			}
			hashSet2.Add(item4.bucketId);
		}
		ULS.SendTraceTag(1848721u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: GetLinksStoreMoveTasks({0}): created {1} move tasks.", GetMoveType(mode), list.Count);
		return list;
	}

	internal static string GetMoveType(LinksStoreTaskMode mode)
	{
		if (mode == LinksStoreTaskMode.QueryLog)
		{
			return "query log";
		}
		return "search analytics";
	}

	private static void AssignEmptyBucket(BucketInfo bucketInfo, LinksStore[] newStores, List<int> newStoreEmptyBucketStat, LinksStoreTaskMode mode, QueryLogSettings queryLogSettings, SearchAnalyticsSettings saSettings)
	{
		int index = 0;
		Guid guid = Guid.Empty;
		int num = int.MaxValue;
		int num2 = 0;
		foreach (LinksStore linksStore in newStores)
		{
			if (newStoreEmptyBucketStat[num2] < num)
			{
				num = newStoreEmptyBucketStat[num2];
				index = num2;
				guid = linksStore.Id;
			}
			num2++;
		}
		newStoreEmptyBucketStat[index]++;
		if (mode == LinksStoreTaskMode.QueryLog)
		{
			queryLogSettings.UpdatePartition((short)bucketInfo.bucketId, guid);
		}
		else
		{
			saSettings.UpdatePartition((short)bucketInfo.bucketId, guid);
		}
		ULS.SendTraceTag(1070037u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "LinksStoresRefactoring: AssignEmptyBucket: {0} bucket {1} is reassigned to store {2}.", GetMoveType(mode), bucketInfo.bucketId, guid);
	}

	private static void AssignBucketToMinStore(Guid oldStoreId, BucketInfo bucketInfo, LinksStore[] newStores, List<int> newStoreStat, List<LinksStoreMoveTaskInfo> moveTasks, LinksStoreTaskMode mode, QueryLogSettings queryLogSettings, SearchAnalyticsSettings saSettings)
	{
		if (bucketInfo.stat == 0)
		{
			Guid id = newStores[0].Id;
			if (mode == LinksStoreTaskMode.QueryLog)
			{
				queryLogSettings.UpdatePartition((short)bucketInfo.bucketId, id);
			}
			else if (bucketInfo.bucketId != 0 || !SearchAdminUtils.IsSpo())
			{
				saSettings.UpdatePartition((short)bucketInfo.bucketId, id);
			}
			ULS.SendTraceTag(1848722u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "LinksStoresRefactoring: AssignBucketToMinStore: {0} empty bucket {1} is reassigned to store {2}.", GetMoveType(mode), bucketInfo.bucketId, id);
			return;
		}
		int index = 0;
		Guid guid = Guid.Empty;
		int num = int.MaxValue;
		int num2 = 0;
		foreach (LinksStore linksStore in newStores)
		{
			if (newStoreStat[num2] < num)
			{
				num = newStoreStat[num2];
				index = num2;
				guid = linksStore.Id;
			}
			num2++;
		}
		LinksStoreMoveTaskInfo linksStoreMoveTaskInfo = new LinksStoreMoveTaskInfo(oldStoreId, guid, bucketInfo.bucketId);
		moveTasks.Add(linksStoreMoveTaskInfo);
		newStoreStat[index] += bucketInfo.stat;
		ULS.SendTraceTag(1070038u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "LinksStoresRefactoring: AssignBucketToMinStore: {0} bucket {1} with {2} items is reassigned to store {3}. New store items count {4}.", GetMoveType(mode), linksStoreMoveTaskInfo.bucketId, bucketInfo.stat, guid, newStoreStat[index]);
	}

	internal static List<BucketInfo> GetStoreBuckets(Guid storeId, int[] bucketStat, LinksStoreTaskMode mode, SearchServiceApplication ssa)
	{
		List<BucketInfo> list = new List<BucketInfo>();
		SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
		string cmdText = ((mode == LinksStoreTaskMode.QueryLog) ? "proc_MSS_QLog_GetLinksStoreBuckets" : "proc_MSS_SearchAnalytics_GetLinksStoreBuckets");
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@linksStoreId", SqlDbType.UniqueIdentifier).Value = storeId;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				int num = (int)sqlDataReader[0];
				BucketInfo bucketInfo = new BucketInfo();
				bucketInfo.bucketId = num;
				bucketInfo.stat = bucketStat[num];
				list.Add(bucketInfo);
			}
		}
		BucketInfoComparer comparer = new BucketInfoComparer();
		list.Sort(comparer);
		return list;
	}

	private static int GetPageImpressionStat(int[] bucketStat, SqlSession lnkStore)
	{
		int num = 0;
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_GetPageImpressionBucketStat");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using SqlDataReader sqlDataReader = lnkStore.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			int num2 = (int)sqlDataReader[0];
			num += (bucketStat[num2] = (int)sqlDataReader[1]);
		}
		return num;
	}

	private static int GetSearchAnalyticsStat(int[] bucketStat, SqlSession lnkStore)
	{
		int num = 0;
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetSearchAnalyticsBucketStat");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using SqlDataReader sqlDataReader = lnkStore.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			short num2 = (short)sqlDataReader[0];
			num += (bucketStat[num2] = (int)sqlDataReader[1]);
		}
		return num;
	}
}
