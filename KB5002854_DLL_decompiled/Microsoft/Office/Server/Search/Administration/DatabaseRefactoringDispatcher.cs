using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class DatabaseRefactoringDispatcher : IRefactoringDispatcher
{
	private enum ServerState
	{
		Active,
		Inactive
	}

	private class ServerInfo
	{
		public string serverName;

		public int batchesAssigned;

		public int activeBatches;

		public bool alive;

		public DateTime markedDeadTime;

		public ServerInfo(string name)
		{
			serverName = name;
			alive = true;
		}
	}

	private class TaskInfo
	{
		public RefactoringTask task;

		public RefactoringTaskScheduler scheduler;

		public TaskInfo(RefactoringTask task)
		{
			this.task = task;
			scheduler = RefactoringTaskScheduler.CreateScheduler(task);
		}
	}

	private class TargetInfo
	{
		public int batchesAssigned;

		public TaskInfo slowestTask;

		public int slowestTaskProgress;

		public static int Compare(TargetInfo x, TargetInfo y)
		{
			return x.batchesAssigned.CompareTo(y.batchesAssigned);
		}
	}

	private class SortedServerList
	{
		private LinkedList<ServerInfo> list;

		public int Count => list.Count;

		public ServerInfo First => list.First.Value;

		public SortedServerList()
		{
			list = new LinkedList<ServerInfo>();
		}

		public void Insert(ServerInfo server)
		{
			LinkedListNode<ServerInfo> linkedListNode = list.First;
			while (linkedListNode != null && linkedListNode.Value.batchesAssigned < server.batchesAssigned)
			{
				linkedListNode = linkedListNode.Next;
			}
			if (linkedListNode == null)
			{
				list.AddLast(server);
			}
			else
			{
				list.AddBefore(linkedListNode, server);
			}
		}

		public void IncFirst()
		{
			ServerInfo first = First;
			list.RemoveFirst();
			first.batchesAssigned++;
			Insert(first);
		}
	}

	public const int MaxParallelThreadsOnServer = 10;

	public const int MaxBatchesPerServer = 20;

	public const int MaxRetriesPerBatch = 3;

	public const int MaxBatchesPerDatabase = 50;

	public const int MaxBatchDelayBeforeReschedule = 300;

	public const int TimeBeforeServerResurrection = 1200;

	private SearchServiceApplication searchApp;

	private TopologyActivationAction action;

	private SortedList<string, ServerInfo> servers;

	private List<TaskInfo> tasks;

	private int progress;

	private bool completed;

	private bool resetExistingBatches;

	public bool IsCompleted => completed;

	public int Progress => progress;

	public DatabaseRefactoringDispatcher(SearchServiceApplication searchApp, TopologyActivationAction action, List<string> serverNames)
	{
		this.searchApp = searchApp;
		this.action = action;
		completed = action.State == TopologyActivationActionState.Finished;
		if (completed)
		{
			progress = 100;
		}
		resetExistingBatches = true;
		tasks = new List<TaskInfo>();
		foreach (RefactoringTask item in (IEnumerable<RefactoringTask>)action.RefactoringTasks)
		{
			tasks.Add(new TaskInfo(item));
		}
		servers = new SortedList<string, ServerInfo>();
		foreach (string serverName in serverNames)
		{
			if (!servers.ContainsKey(serverName))
			{
				servers.Add(serverName, new ServerInfo(serverName));
				SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers).GetValue<SPServer>(serverName);
				if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
				{
					string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.NoServer), new object[1] { serverName });
					throw new DatabaseRefactoringException(message);
				}
				RefactoringJobDefinition.ScheduleOn(this.searchApp, value);
			}
		}
	}

	private void RefreshTasksProgress(Dictionary<Guid, TargetInfo> tasksByTargetId)
	{
		bool flag = true;
		int num = 0;
		int num2 = 0;
		foreach (TaskInfo task in tasks)
		{
			task.scheduler.Refresh();
			List<int> parts;
			SearchApi.RefactoringTaskInfo refactoringTask = searchApp.SettingsSearchApi.GetRefactoringTask(task.task.Id, out parts);
			task.task.Refresh(refactoringTask);
			int num3 = task.task.Progress;
			num += num3;
			if (task.task.State != RefactoringTaskState.Completed)
			{
				Guid targetDatabaseId = task.scheduler.TargetDatabaseId;
				if (!tasksByTargetId.ContainsKey(targetDatabaseId))
				{
					tasksByTargetId.Add(targetDatabaseId, new TargetInfo());
				}
				TargetInfo targetInfo = tasksByTargetId[targetDatabaseId];
				if (targetInfo.slowestTask == null || num3 < targetInfo.slowestTaskProgress)
				{
					targetInfo.slowestTask = task;
					targetInfo.slowestTaskProgress = num3;
				}
				flag = false;
			}
			else
			{
				num2++;
			}
		}
		ULS.SendTraceTag(1070025u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefactoringTaskDispatcher: Refresh. Tasks completed '{0}'.", num2);
		if (flag)
		{
			completed = true;
			action.State = TopologyActivationActionState.Finished;
		}
		progress = ((tasks.Count > 0) ? (num / tasks.Count) : 100);
	}

	private void ResetExistingBatches(SortedServerList serversByLoad, ref List<SearchApi.RefactoringTaskBatchInfo> batchesToReschedule)
	{
		foreach (TaskInfo task in tasks)
		{
			if (task.task.State != RefactoringTaskState.Completed && task.scheduler.Batches != null)
			{
				batchesToReschedule.AddRange(task.scheduler.Batches);
			}
		}
		foreach (ServerInfo value in servers.Values)
		{
			serversByLoad.Insert(value);
		}
	}

	private void RecountBatches(SortedServerList serversByLoad, Dictionary<Guid, TargetInfo> tasksByTargetId, ref List<SearchApi.RefactoringTaskBatchInfo> batchesToReschedule)
	{
		foreach (ServerInfo value2 in servers.Values)
		{
			value2.batchesAssigned = 0;
			value2.activeBatches = 0;
		}
		foreach (TargetInfo value3 in tasksByTargetId.Values)
		{
			value3.batchesAssigned = 0;
		}
		foreach (TaskInfo task in tasks)
		{
			if (task.task.State == RefactoringTaskState.Completed || task.scheduler.Batches == null)
			{
				continue;
			}
			foreach (SearchApi.RefactoringTaskBatchInfo batch in task.scheduler.Batches)
			{
				if (batch.state == SearchApi.RefactoringTaskBatchState.Finished)
				{
					continue;
				}
				string serverName = batch.serverName;
				if (!servers.TryGetValue(serverName, out var value))
				{
					ULS.SendTraceTag(1684682355u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefactoringTaskDispatcher: a batch is assigned to the server {0} which is not know to the dispatcher. Rescheduling on a different server.", serverName);
					batchesToReschedule.Add(batch);
					continue;
				}
				value.batchesAssigned++;
				if (!((DateTime.UtcNow - batch.heartbeatTime).TotalSeconds > 300.0) || !((DateTime.UtcNow - batch.assignedTime).TotalSeconds > 300.0))
				{
					value.activeBatches++;
				}
				if (!value.alive)
				{
					batchesToReschedule.Add(batch);
				}
				Guid targetDatabaseId = task.scheduler.TargetDatabaseId;
				TargetInfo targetInfo = tasksByTargetId[targetDatabaseId];
				targetInfo.batchesAssigned++;
			}
		}
		foreach (ServerInfo value4 in servers.Values)
		{
			if (value4.alive && value4.activeBatches == 0 && value4.batchesAssigned > 0)
			{
				ULS.SendTraceTag(1070026u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefactoringTaskDispatcher: Mark server '{0}' as dead.", value4.serverName, value4.alive);
				value4.alive = false;
				value4.markedDeadTime = DateTime.UtcNow;
			}
			else if (!value4.alive && (DateTime.UtcNow - value4.markedDeadTime).TotalSeconds > 1200.0)
			{
				ULS.SendTraceTag(1070027u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefactoringTaskDispatcher: Mark server '{0}' as alive.", value4.serverName, value4.alive);
				value4.alive = true;
			}
			if (value4.alive)
			{
				serversByLoad.Insert(value4);
			}
		}
		if (serversByLoad.Count == 0)
		{
			ULS.SendTraceTag(1070028u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefactoringTaskDispatcher: No alive servers.");
			string message = StringResourceManager.GetString(LocStringId.DatabaseRefactoringAllServersDead);
			throw new DatabaseRefactoringException(message);
		}
	}

	public void Update()
	{
		if (completed)
		{
			return;
		}
		Dictionary<Guid, TargetInfo> dictionary = new Dictionary<Guid, TargetInfo>();
		RefreshTasksProgress(dictionary);
		SortedServerList sortedServerList = new SortedServerList();
		List<SearchApi.RefactoringTaskBatchInfo> batchesToReschedule = new List<SearchApi.RefactoringTaskBatchInfo>();
		if (resetExistingBatches)
		{
			ResetExistingBatches(sortedServerList, ref batchesToReschedule);
		}
		else
		{
			RecountBatches(sortedServerList, dictionary, ref batchesToReschedule);
		}
		if (batchesToReschedule != null)
		{
			foreach (SearchApi.RefactoringTaskBatchInfo item in batchesToReschedule)
			{
				ServerInfo first = sortedServerList.First;
				sortedServerList.IncFirst();
				searchApp.SettingsSearchApi.UpdateRefactoringTaskBatchServer(item.id, first.serverName);
			}
		}
		List<TargetInfo> list = new List<TargetInfo>(dictionary.Values);
		list.Sort(TargetInfo.Compare);
		foreach (TargetInfo item2 in list)
		{
			if (sortedServerList.First.batchesAssigned > 20)
			{
				break;
			}
			TaskInfo slowestTask = item2.slowestTask;
			if (slowestTask == null)
			{
				continue;
			}
			while (item2.batchesAssigned < 50)
			{
				ServerInfo first2 = sortedServerList.First;
				if (first2.batchesAssigned > 20 || !slowestTask.scheduler.ScheduleNextBatchOn(first2.serverName))
				{
					break;
				}
				sortedServerList.IncFirst();
				item2.batchesAssigned++;
			}
		}
		if (resetExistingBatches)
		{
			resetExistingBatches = false;
		}
	}
}
