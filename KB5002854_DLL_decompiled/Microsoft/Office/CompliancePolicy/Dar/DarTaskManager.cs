using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.Dar;

public class DarTaskManager
{
	private const string LoggingClientId = "DarTaskManager";

	private readonly DarServiceProvider darServiceProvider;

	public DarServiceProvider ServiceProvider => darServiceProvider;

	public ExecutionLog ExecutionLog
	{
		get
		{
			if (darServiceProvider == null)
			{
				return null;
			}
			return darServiceProvider.ExecutionLog;
		}
	}

	public DarTaskManager(DarServiceProvider darServiceProvider)
	{
		this.darServiceProvider = darServiceProvider;
	}

	public static string GetPerfCounterFromTaskState(DarTaskState state)
	{
		return state switch
		{
			DarTaskState.Cancelled => "DAR Tasks In State Cancelled", 
			DarTaskState.Completed => "DAR Tasks In State Completed", 
			DarTaskState.Failed => "DAR Tasks In State Failed", 
			DarTaskState.Ready => "DAR Tasks In State Ready", 
			DarTaskState.Paused => "DAR Tasks In State Paused", 
			DarTaskState.Running => "DAR Tasks In State Running", 
			_ => string.Empty, 
		};
	}

	public static List<string> GetDarTaskTypes(DarTaskCategory taskCategory)
	{
		List<string> list = new List<string>(2);
		switch (taskCategory)
		{
		case DarTaskCategory.Urgent:
			list.Add("Common.BindingApplication");
			list.Add("Common.TaskGenerator");
			break;
		case DarTaskCategory.High:
			list.Add("Common.DLPApplication");
			break;
		case DarTaskCategory.Medium:
			list.Add("Common.Retention");
			break;
		case DarTaskCategory.Low:
			list.Add("Common.NoOp");
			break;
		}
		return list;
	}

	public void Enqueue(DarTask task)
	{
		task.TaskState = DarTaskState.Ready;
		task.TaskQueuedTime = DateTime.UtcNow;
		task.SaveStateToSerializedData(this);
		darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, task.CorrelationId, $"Enqueuing {task}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager0.ToString()));
		using (new OperationContext(task.CorrelationId))
		{
			DarTaskAggregate darTaskAggregate = darServiceProvider.DarTaskAggregateProvider.Find(task.TenantId, task.TaskType);
			if (!darTaskAggregate.Enabled)
			{
				throw new DarApplicationException(DarApplicationException.ErrorType.DarAggregateDisabled);
			}
			List<ResourceUsage> throttledResourcesForEnqueuing = darTaskAggregate.GetThrottledResourcesForEnqueuing();
			if (throttledResourcesForEnqueuing.Any())
			{
				darServiceProvider.ExecutionLog.LogWarnining("DarTaskManager", task.TenantId, task.CorrelationId, $"TaskId: {task.Id}, Task state: {task.TaskState}, Data: {task.SerializedTaskData}. ResourceInfo: {GetThrottlingMessage(throttledResourcesForEnqueuing)}.", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager13.ToString()));
			}
			darTaskAggregate.RecordResourceUsage(task);
			darServiceProvider.DarTaskAggregateProvider.Save(darTaskAggregate);
			darServiceProvider.PerformanceCounter.Increment("DAR Tasks In State Ready");
			darServiceProvider.DarTaskQueue.Enqueue(task);
		}
	}

	public void Cancel(DarTask task)
	{
		UpdateTaskState(task, DarTaskState.Cancelled);
	}

	public void Pause(DarTask task)
	{
		UpdateTaskState(task, DarTaskState.Paused);
	}

	public void Resume(DarTask task)
	{
		UpdateTaskState(task, DarTaskState.Ready);
	}

	public IEnumerable<DarTask> Dequeue(int taskCount, DarTaskCategory category)
	{
		return Dequeue(taskCount, category, null);
	}

	public IEnumerable<DarTask> Dequeue(int taskCount, DarTaskCategory category, object availableResource)
	{
		IEnumerable<DarTask> source = darServiceProvider.DarTaskQueue.Dequeue(taskCount, category, availableResource);
		darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, null, string.Format("Dequeued {0}/{1} task(s), category:{2}, availableResources:{3}. Dequeued Tasks: {4}", source.Count(), taskCount.ToString(), category.ToString(), availableResource ?? "<null>", string.Join(",", source = source.ToArray())), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager1.ToString()));
		IEnumerable<DarTask> rawTasks = source.Where(ShouldDequeue);
		return DeserializeTaskData(rawTasks);
	}

	public bool ShouldDequeue(DarTask task)
	{
		if (ShouldContinue(task, askWorkload: false, out var additionalInformation) == DarTaskExecutionCommand.ContinueExecution)
		{
			return true;
		}
		ServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, task.CorrelationId, $"Stopping invoking due to ShouldContinue: {additionalInformation}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager4.ToString()));
		return false;
	}

	public DarTaskExecutionCommand ShouldContinue(DarTask task, out string additionalInformation)
	{
		return ShouldContinue(task, askWorkload: true, out additionalInformation);
	}

	public DarTaskExecutionCommand ShouldContinue(DarTask task, bool askWorkload, out string additionalInformation)
	{
		additionalInformation = null;
		DarTaskAggregate darTaskAggregate = darServiceProvider.DarTaskAggregateProvider.Find(task.TenantId, task.TaskType);
		List<ResourceUsage> throttledResourcesForExecution = darTaskAggregate.GetThrottledResourcesForExecution();
		if (throttledResourcesForExecution.Any())
		{
			additionalInformation = GetThrottlingMessage(throttledResourcesForExecution);
			darServiceProvider.ExecutionLog.LogWarnining("DarTaskManager", task.TenantId, task.CorrelationId, $"TaskId: {task.Id}, Task state: {task.TaskState}, Data: {task.SerializedTaskData}. ResourceInfo: {additionalInformation}.", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager12.ToString()));
			if (darTaskAggregate.RecurrenceType == RecurrenceType.None)
			{
				return DarTaskExecutionCommand.YieldTask;
			}
		}
		task = ServiceProvider.DarTaskQueue.GetTasks(new DarFilter
		{
			TenantId = task.TenantId,
			TaskId = task.Id
		}).FirstOrDefault();
		if (task != null)
		{
			if (task.TaskState == DarTaskState.Cancelled)
			{
				additionalInformation = "Canceled";
				return DarTaskExecutionCommand.CancelTask;
			}
			if (task.TaskState == DarTaskState.Paused)
			{
				additionalInformation = "Paused";
				return DarTaskExecutionCommand.PauseTask;
			}
			if (askWorkload)
			{
				return darServiceProvider.DarWorkloadHost.ShouldContinue(task, out additionalInformation);
			}
		}
		return DarTaskExecutionCommand.ContinueExecution;
	}

	public void UpdateTaskState(DarTask darTask, DarTaskState newState)
	{
		if (darTask == null)
		{
			throw new ArgumentNullException("darTask");
		}
		if (newState == darTask.TaskState)
		{
			return;
		}
		darTask.TaskState = newState;
		if (DarTask.FinalTaskStates.Contains(darTask.TaskState) || (darTask.TaskState == DarTaskState.Ready && darTask.PreviousTaskState == DarTaskState.Running))
		{
			using (new OperationContext(darTask.CorrelationId))
			{
				DarTaskAggregate darTaskAggregate = ServiceProvider.DarTaskAggregateProvider.Find(darTask.TenantId, darTask.TaskType);
				darTaskAggregate.RecordResourceUsage(darTask);
				ServiceProvider.DarTaskAggregateProvider.Save(darTaskAggregate);
			}
		}
		darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, darTask.CorrelationId, $"Updating {darTask.Id} task state {darTask.PreviousTaskState}->{darTask.TaskState}, Data: {darTask.SerializedTaskData}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager2.ToString()));
		darServiceProvider.DarTaskQueue.UpdateTask(darTask);
		if (GetStatePerfCounterValue(darTask.PreviousTaskState) >= 1)
		{
			IncrementStatePerfCounter(darTask.PreviousTaskState, -1);
		}
		else
		{
			darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, darTask.CorrelationId, $"Perf counter of task state {darTask.PreviousTaskState} is in bad state. The value is {GetStatePerfCounterValue(darTask.PreviousTaskState)}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager11.ToString()));
		}
		IncrementStatePerfCounter(darTask.TaskState, 1);
		if (DarTask.FinalTaskStates.Contains(darTask.TaskState))
		{
			TimeSpan timeSpan = darTask.TaskCompletionTime.Subtract(darTask.TaskQueuedTime);
			darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, darTask.CorrelationId, $"From queue time to {darTask.TaskState} took {timeSpan}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager3.ToString()));
			ServiceProvider.PerformanceCounter.IncrementBy("DAR Task Average Duration", timeSpan.Ticks, "DAR Task Average Duration Base");
			TimeSpan timeSpan2 = darTask.TaskCompletionTime.Subtract(darTask.TaskExecutionStartTime);
			darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, darTask.CorrelationId, $"From exection time to {darTask.TaskState} took {timeSpan2}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager5.ToString()));
			TimeSpan taskActualExecutionTime = darTask.TaskActualExecutionTime;
			darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, darTask.CorrelationId, $"Actual execution time to {darTask.TaskState} took {taskActualExecutionTime}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager7.ToString()));
			ServiceProvider.PerformanceCounter.IncrementBy("DAR Task Average Execution Duration", timeSpan2.Ticks, "DAR Task Average Execution Duration Base");
			ServiceProvider.PerformanceCounter.IncrementBy("DAR Task Average Actual Execution Duration", taskActualExecutionTime.Ticks, "DAR Task Average Actual Execution Duration Base");
			TimeSpan timeSpan3 = darTask.TaskExecutionStartTime.Subtract(darTask.TaskQueuedTime);
			darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, darTask.CorrelationId, $"Total queue time took {timeSpan3}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager6.ToString()));
			ServiceProvider.PerformanceCounter.IncrementBy("DAR Task Average Queue Duration", timeSpan3.Ticks, "DAR Task Average Queue Duration Base");
		}
	}

	public IEnumerable<DarTask> GetCompletedTasks(DateTime minCompletionTime)
	{
		return GetCompletedTasks(minCompletionTime, null, null);
	}

	public IEnumerable<DarTask> GetCompletedTasks(DateTime minCompletionTime, string taskType)
	{
		return GetCompletedTasks(minCompletionTime, taskType, null);
	}

	public IEnumerable<DarTask> GetCompletedTasks(DateTime minCompletionTime, string taskType, string tenantId)
	{
		return DeserializeTaskData(darServiceProvider.DarTaskQueue.GetTasks(new DarFilter
		{
			MinCompletionTime = minCompletionTime,
			TaskType = taskType,
			TenantId = tenantId,
			TaskStates = new DarTaskState[3]
			{
				DarTaskState.Completed,
				DarTaskState.Cancelled,
				DarTaskState.Failed
			}
		}));
	}

	public IEnumerable<DarTask> GetTasks(DarFilter filter)
	{
		return DeserializeTaskData(darServiceProvider.DarTaskQueue.GetTasks(filter));
	}

	public void CleanAndFixUpTasks(string taskType, string tenantId)
	{
		DarTaskAggregate darTaskAggregate = darServiceProvider.DarTaskAggregateProvider.Find(tenantId, taskType);
		int expirationInDays = darTaskAggregate.ExpirationInDays;
		DarFilter darFilter = new DarFilter();
		darFilter.TaskStates = new DarTaskState[2]
		{
			DarTaskState.Completed,
			DarTaskState.Failed
		};
		darFilter.TaskType = taskType;
		darFilter.TenantId = tenantId;
		darFilter.MaxCompletionTime = DateTime.UtcNow.AddDays(expirationInDays * -1);
		DarFilter darTaskFilter = darFilter;
		CleanUpTasks(taskType, tenantId, darTaskFilter);
		FixUpTasks(taskType, tenantId);
	}

	public void FixUpTasks(string taskType, string tenantId)
	{
		DarTaskAggregate darTaskAggregate = darServiceProvider.DarTaskAggregateProvider.Find(tenantId, taskType);
		bool flag = false;
		if (taskType == "Common.BindingApplication")
		{
			if (darTaskAggregate.RecurrenceType == RecurrenceType.Recurrent)
			{
				darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, null, string.Format(CultureInfo.InvariantCulture, "Setting recurrence type of BindingApplication task in tenant {0} to None.", new object[1] { tenantId }), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager8.ToString()));
				darTaskAggregate.RecurrenceType = RecurrenceType.None;
				flag = true;
			}
			if (darTaskAggregate.ExpirationInDays <= 0)
			{
				darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, null, string.Format(CultureInfo.InvariantCulture, "Setting ExpirationInDays of BindingApplication task in tenant {0} to 3.", new object[1] { tenantId }), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager8.ToString()));
				darTaskAggregate.ExpirationInDays = 3;
				flag = true;
			}
			if (flag)
			{
				darServiceProvider.DarTaskAggregateProvider.Save(darTaskAggregate);
			}
		}
		else
		{
			if (!(taskType == "Common.TaskGenerator"))
			{
				return;
			}
			if (darTaskAggregate.RecurrenceType == RecurrenceType.Recurrent)
			{
				if (!darServiceProvider.DarTaskAggregateProvider.FindAll(darTaskAggregate.ScopeId).Any((DarTaskAggregate taskAggregate) => taskAggregate.TaskType != "Common.TaskGenerator" && taskAggregate.RecurrenceType == RecurrenceType.Recurrent))
				{
					darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, null, string.Format(CultureInfo.InvariantCulture, "Setting recurrence type of  task generator task in tenant {0} to None.", new object[1] { tenantId }), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager8.ToString()));
					darTaskAggregate.RecurrenceType = RecurrenceType.None;
					darServiceProvider.DarTaskAggregateProvider.Save(darTaskAggregate);
				}
			}
			else if (darServiceProvider.DarTaskAggregateProvider.FindAll(darTaskAggregate.ScopeId).Any((DarTaskAggregate taskAggregate) => taskAggregate.RecurrenceType == RecurrenceType.Recurrent))
			{
				darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, null, string.Format(CultureInfo.InvariantCulture, "Setting recurrence type of  task generator task in tenant {0} to Recurrent", new object[1] { tenantId }), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager9.ToString()));
				darTaskAggregate.RecurrenceType = RecurrenceType.Recurrent;
				darServiceProvider.DarTaskAggregateProvider.Save(darTaskAggregate);
			}
			DarFilter darFilter = new DarFilter();
			darFilter.TaskStates = new DarTaskState[1] { DarTaskState.Ready };
			darFilter.TaskType = taskType;
			darFilter.TenantId = tenantId;
			DarFilter filter = darFilter;
			IEnumerable<DarTask> tasks = darServiceProvider.DarTaskQueue.GetTasks(filter);
			if (!tasks.Any() && darTaskAggregate.RecurrenceType != RecurrenceType.None)
			{
				darServiceProvider.ExecutionLog.LogInformation("DarTaskManager", null, null, string.Format(CultureInfo.InvariantCulture, "Seeding task generator task in tenant {0}", new object[1] { tenantId }), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTaskManager10.ToString()));
				DarTask darTask = darServiceProvider.DarTaskFactory.CreateTask("Common.TaskGenerator");
				darTask.MinTaskScheduleTime = DateTime.UtcNow;
				darTask.TenantId = darTaskAggregate.ScopeId;
				darTask.TaskSynchronizationOption = TaskSynchronizationOption.Serialize;
				darTask.TaskSynchronizationKey = "Common.TaskGenerator";
				darServiceProvider.DarTaskQueue.Enqueue(darTask);
			}
		}
	}

	public void CleanUpTasks(string taskType, string tenantId, DarFilter darTaskFilter)
	{
		darServiceProvider.DarTaskQueue.DeleteTasks(darTaskFilter);
	}

	private static string GetThrottlingMessage(List<ResourceUsage> throttledResources)
	{
		return "Current balance resource is negative: " + string.Join(",", throttledResources.Select((ResourceUsage r) => r.GetType().Name + ": " + r.CurrentBalance).ToArray());
	}

	private IEnumerable<DarTask> DeserializeTaskData(IEnumerable<DarTask> rawTasks)
	{
		foreach (DarTask task in rawTasks)
		{
			task.RestoreStateFromSerializedData(this);
			yield return task;
		}
	}

	private void IncrementStatePerfCounter(DarTaskState state, int delta)
	{
		string perfCounterFromTaskState = GetPerfCounterFromTaskState(state);
		if (!string.IsNullOrEmpty(perfCounterFromTaskState))
		{
			ServiceProvider.PerformanceCounter.IncrementBy(perfCounterFromTaskState, delta);
		}
	}

	private long GetStatePerfCounterValue(DarTaskState state)
	{
		string perfCounterFromTaskState = GetPerfCounterFromTaskState(state);
		if (!string.IsNullOrEmpty(perfCounterFromTaskState))
		{
			return ServiceProvider.PerformanceCounter.GetValue(perfCounterFromTaskState);
		}
		return 0L;
	}
}
