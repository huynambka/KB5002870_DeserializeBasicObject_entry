using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class LinksStoresRefactoringDispatcher : IRefactoringDispatcher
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

	private SearchServiceApplication searchApp;

	private TopologyActivationAction action;

	private SortedList<string, ServerInfo> servers;

	private List<TaskInfo> tasks;

	private int progress;

	private bool completed;

	private bool resetExistingBatches;

	public bool IsCompleted => completed;

	public int Progress => progress;

	public LinksStoresRefactoringDispatcher(SearchServiceApplication searchApp, TopologyActivationAction action, List<string> serverNames)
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
		int num = 0;
		while (num < tasks.Count)
		{
			foreach (string key in servers.Keys)
			{
				tasks[num].scheduler.ScheduleNextBatchOn(key);
				num++;
				if (num >= tasks.Count)
				{
					break;
				}
			}
		}
	}

	private void RefreshTasksProgress()
	{
		bool flag = true;
		int num = 0;
		int num2 = 0;
		foreach (TaskInfo task in tasks)
		{
			task.scheduler.Refresh();
			int num3 = task.task.Progress;
			num += num3;
			if (task.task.State != RefactoringTaskState.Completed)
			{
				flag = false;
			}
			else
			{
				num2++;
			}
		}
		ULS.SendTraceTag(1070044u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "RefactoringTaskDispatcher: Refresh. Tasks completed '{0}'.", num2);
		if (flag)
		{
			completed = true;
			action.State = TopologyActivationActionState.Finished;
			action.Finish();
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

	private void RecountBatches(SortedServerList serversByLoad, ref List<SearchApi.RefactoringTaskBatchInfo> batchesToReschedule)
	{
		foreach (ServerInfo value2 in servers.Values)
		{
			value2.batchesAssigned = 0;
			value2.activeBatches = 0;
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
					ULS.SendTraceTag(1070045u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefactoringTaskDispatcher: a batch is assigned to the server {0} which is not know to the dispatcher. Rescheduling on a different server.", serverName);
					batchesToReschedule.Add(batch);
					continue;
				}
				value.batchesAssigned++;
				if (batch.errorCount >= 3)
				{
					string errorMessageFromBatch = task.scheduler.GetErrorMessageFromBatch(batch);
					throw new DatabaseRefactoringException(errorMessageFromBatch);
				}
				if (!((DateTime.UtcNow - batch.heartbeatTime).TotalSeconds > 300.0) || !((DateTime.UtcNow - batch.assignedTime).TotalSeconds > 300.0))
				{
					value.activeBatches++;
				}
				if (!value.alive)
				{
					batchesToReschedule.Add(batch);
				}
			}
		}
		foreach (ServerInfo value3 in servers.Values)
		{
			if (value3.alive && value3.activeBatches == 0 && value3.batchesAssigned > 0)
			{
				ULS.SendTraceTag(1070046u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "RefactoringTaskDispatcher: Mark server '{0}' as dead.", value3.serverName, value3.alive);
				value3.alive = false;
				value3.markedDeadTime = DateTime.UtcNow;
			}
			else if (!value3.alive && (DateTime.UtcNow - value3.markedDeadTime).TotalSeconds > 1200.0)
			{
				ULS.SendTraceTag(1070047u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "RefactoringTaskDispatcher: Mark server '{0}' as alive.", value3.serverName, value3.alive);
				value3.alive = true;
			}
			if (value3.alive)
			{
				serversByLoad.Insert(value3);
			}
		}
		if (serversByLoad.Count == 0)
		{
			ULS.SendTraceTag(1070048u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "RefactoringTaskDispatcher: No alive servers.");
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
		RefreshTasksProgress();
		SortedServerList sortedServerList = new SortedServerList();
		List<SearchApi.RefactoringTaskBatchInfo> batchesToReschedule = new List<SearchApi.RefactoringTaskBatchInfo>();
		if (resetExistingBatches)
		{
			ResetExistingBatches(sortedServerList, ref batchesToReschedule);
		}
		else
		{
			RecountBatches(sortedServerList, ref batchesToReschedule);
		}
		if (batchesToReschedule == null)
		{
			return;
		}
		foreach (SearchApi.RefactoringTaskBatchInfo item in batchesToReschedule)
		{
			ServerInfo first = sortedServerList.First;
			sortedServerList.IncFirst();
			searchApp.SettingsSearchApi.UpdateRefactoringTaskBatchServer(item.id, first.serverName);
		}
	}
}
