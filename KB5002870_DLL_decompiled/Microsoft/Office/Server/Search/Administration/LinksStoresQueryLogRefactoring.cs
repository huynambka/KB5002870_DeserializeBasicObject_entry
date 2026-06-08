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
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

public static class LinksStoresQueryLogRefactoring
{
	internal const string LinksStoreQLogRefactoringActionName = "LinksStoreQLogRefactoring";

	public static void StartQueryLogsRefactoring(SearchServiceApplication ssa, Guid newSearchTopologyId, LinksStore[] oldStores, LinksStore[] newStores)
	{
		SearchAnalyticsSettings saSettings = new SearchAnalyticsSettings(ssa);
		ULS.SendTraceTag(18618139u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Refactoring Query logs.", ((SPPersistedObject)ssa).Name);
		QueryLogSettings queryLogSettings = new QueryLogSettings(ssa);
		while (IsQueryLogJobRunning())
		{
			LinksStoresRefactoring.CheckIfAborted(saSettings);
			Thread.Sleep(5000);
		}
		LinksStoresRefactoring.AccessSearchApiWithRetries(LinksStoresRefactoring.SearchApiMode.SetSearchAppState, ref ssa);
		queryLogSettings.LinksStoreRepartitioningInProgress = true;
		QueryLogProcessor queryLogProcessor = new QueryLogProcessor(ssa);
		queryLogProcessor.ProcessRawQueryLogs();
		ULS.SendTraceTag(18618140u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Refactoring query logs.", ((SPPersistedObject)ssa).Name);
		TopologyActivationActionCollection actions = new TopologyActivationActionCollection(ssa, newSearchTopologyId);
		IRefactoringDispatcher refactoringDispatcher = CreateLinksStoreTasksDispatcher(ref ssa, oldStores, newStores, actions, queryLogSettings);
		refactoringDispatcher.Update();
	}

	public static bool IsQueryLogsRefactoringComplete(SearchServiceApplication ssa, Guid searchTopologyId)
	{
		TopologyActivationActionCollection topologyActivationActionCollection = new TopologyActivationActionCollection(ssa, searchTopologyId);
		topologyActivationActionCollection.EnsureRefresh();
		if (topologyActivationActionCollection.TryGetValue("LinksStoreQLogRefactoring", out var value))
		{
			List<string> list = new List<string>();
			list.Add(ssa.AdminComponent.ServerName);
			List<string> serverNames = list;
			LinksStoresRefactoringDispatcher linksStoresRefactoringDispatcher = new LinksStoresRefactoringDispatcher(ssa, value, serverNames);
			linksStoresRefactoringDispatcher.Update();
			return linksStoresRefactoringDispatcher.IsCompleted;
		}
		throw new Exception(string.Format(CultureInfo.InvariantCulture, "No such TopologyActivationAction with name {0}: {1}LinksStoreQLogRefactoring", new object[1] { searchTopologyId }));
	}

	public static void CompleteQueryLogsRefactoring(SearchServiceApplication ssa, LinksStore[] oldStores, LinksStore[] newStores)
	{
		QueryLogSettings queryLogSettings = new QueryLogSettings(ssa);
		ConfigureQLogNormalIndexes(oldStores, newStores, ssa);
		queryLogSettings.LinksStoreRepartitioningInProgress = false;
	}

	internal static bool IsQueryLogJobRunning()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		SPJobDefinition instance = (SPJobDefinition)(object)QueryLogJobDefinition.GetInstance(local);
		if ((SPPersistedObject)(object)instance != (SPPersistedObject)null)
		{
			SPService service = instance.Service;
			if ((SPPersistedObject)(object)service != (SPPersistedObject)null)
			{
				foreach (SPRunningJob item in (SPBaseCollection)service.RunningJobs)
				{
					SPRunningJob val = item;
					if (object.Equals(val.JobDefinitionId, ((SPPersistedObject)instance).Id))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private static IRefactoringDispatcher CreateLinksStoreTasksDispatcher(ref SearchServiceApplication ssa, LinksStore[] oldStores, LinksStore[] newStores, TopologyActivationActionCollection actions, QueryLogSettings queryLogSettings)
	{
		TopologyActivationAction topologyActivationAction = actions.EnsureAction("LinksStoreQLogRefactoring");
		List<LinksStoresRefactoring.LinksStoreMoveTaskInfo> linksStoreMoveTasks = LinksStoresRefactoring.GetLinksStoreMoveTasks(oldStores, newStores, LinksStoresRefactoring.LinksStoreTaskMode.QueryLog, queryLogSettings, null, ssa);
		if (linksStoreMoveTasks.Count > 0)
		{
			ConfigureQLogRepartitioningIndexes(oldStores, newStores, ssa);
		}
		EnsureLinksStoreQueryLogTasksSet(topologyActivationAction, linksStoreMoveTasks);
		topologyActivationAction.Start();
		int num = 1;
		while (ssa.AdminComponent.ServerName == null)
		{
			if (num > 5)
			{
				throw new InvalidOperationException("LinksStoresRefactoring: Could not find ServerName for AdminComponent.");
			}
			ULS.SendTraceTag(18618141u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Could not find name of AdminComponent, attempt {0}. Retrying.", num);
			Thread.Sleep(TimeSpan.FromSeconds(10.0));
			num++;
			ssa = (SearchServiceApplication)((SPPersistedObject)ssa).Clone();
		}
		List<string> list = new List<string>();
		list.Add(ssa.AdminComponent.ServerName);
		return new LinksStoresRefactoringDispatcher(ssa, topologyActivationAction, list);
	}

	private static void ConfigureQLogRepartitioningIndexes(LinksStore[] oldStores, LinksStore[] newStores, SearchServiceApplication ssa)
	{
		ULS.SendTraceTag(18618142u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Configuring repartitioning query logging indexes.", ((SPPersistedObject)ssa).Name);
		IEnumerable<LinksStore> source = oldStores.Union(newStores, new LinksStoresRefactoring.LinksStoreComparer());
		Parallel.ForEach(source, delegate(LinksStore db)
		{
			ULS.SendTraceTag(18618143u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Configuring repartitioning indexes for db {1}.", ((SPPersistedObject)ssa).Name, db.Id);
			SqlSession sqlSession = db.Database.SqlSession;
			using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_ConfigureQLogRepartitioningIndexes"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlSession.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(18618144u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Completed configuring repartitioning indexes for db {1}.", ((SPPersistedObject)ssa).Name, db.Id);
		});
		ULS.SendTraceTag(18618145u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Completed configuring repartitioning query logging indexes.", ((SPPersistedObject)ssa).Name);
	}

	private static void ConfigureQLogNormalIndexes(LinksStore[] oldStores, LinksStore[] newStores, SearchServiceApplication ssa)
	{
		ULS.SendTraceTag(18618146u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Configuring normal query logging indexes.", ((SPPersistedObject)ssa).Name);
		IEnumerable<LinksStore> source = oldStores.Union(newStores, new LinksStoresRefactoring.LinksStoreComparer());
		Parallel.ForEach(source, delegate(LinksStore db)
		{
			ULS.SendTraceTag(18618147u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Configuring normal indexes for db {1}.", ((SPPersistedObject)ssa).Name, db.Id);
			SqlSession sqlSession = db.Database.SqlSession;
			using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_ConfigureQLogNormalIndexes"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlSession.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(18618176u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Completed configuring normal indexes for db {1}.", ((SPPersistedObject)ssa).Name, db.Id);
		});
		ULS.SendTraceTag(18618177u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: for SearchApplication '{0}': Completed configuring normal query logging indexes.", ((SPPersistedObject)ssa).Name);
	}

	internal static void EnsureLinksStoreQueryLogTasksSet(TopologyActivationAction linksStoreAction, List<LinksStoresRefactoring.LinksStoreMoveTaskInfo> tasks)
	{
		Dictionary<LinksStoresRefactoring.LinksStoreMoveDirection, int> dictionary = new Dictionary<LinksStoresRefactoring.LinksStoreMoveDirection, int>();
		foreach (RefactoringTask item in (IEnumerable<RefactoringTask>)linksStoreAction.RefactoringTasks)
		{
			dictionary[new LinksStoresRefactoring.LinksStoreMoveDirection(item.SourceComponentId, item.DestinationComponentId)] = item.Id;
		}
		foreach (LinksStoresRefactoring.LinksStoreMoveTaskInfo task in tasks)
		{
			if (!dictionary.ContainsKey(new LinksStoresRefactoring.LinksStoreMoveDirection(task.fromLinksStoreId, task.toLinksStoreId)))
			{
				ULS.SendTraceTag(18618178u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: EnsureLinksStoreTasksSet: creating new links store move task: {0} bucket {1}, from {2}, to {3}.", LinksStoresRefactoring.GetMoveType(LinksStoresRefactoring.LinksStoreTaskMode.QueryLog), task.bucketId, task.fromLinksStoreId, task.toLinksStoreId);
				List<int> list = new List<int>();
				list.Add(task.bucketId);
				linksStoreAction.RefactoringTasks.Create(RefactoringTaskType.LinksStoreMove, task.fromLinksStoreId, task.toLinksStoreId, 0L, 1L, list);
			}
		}
	}
}
