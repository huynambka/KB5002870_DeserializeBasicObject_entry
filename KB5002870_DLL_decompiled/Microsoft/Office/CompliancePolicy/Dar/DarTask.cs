using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.Dar;

public abstract class DarTask
{
	private const string LoggingClientId = "DarTask";

	private DarTaskState taskState;

	public static IEnumerable<DarTaskState> FinalTaskStates => new DarTaskState[3]
	{
		DarTaskState.Completed,
		DarTaskState.Failed,
		DarTaskState.Cancelled
	};

	public string Id { get; set; }

	public virtual string CorrelationId => Id;

	public string Name { get; set; }

	public abstract string TaskType { get; }

	public string TenantId { get; set; }

	public virtual DarTaskCategory Category { get; set; }

	public DateTime TaskLastExecutionStartTime { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public int Priority { get; set; }

	public TaskSynchronizationOption TaskSynchronizationOption { get; set; }

	public string TaskSynchronizationKey { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DarTaskState PreviousTaskState { get; private set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DarTaskState TaskState
	{
		get
		{
			return taskState;
		}
		set
		{
			DarTaskState darTaskState = taskState;
			taskState = value;
			if (taskState == darTaskState)
			{
				return;
			}
			DateTime utcNow = DateTime.UtcNow;
			switch (taskState)
			{
			case DarTaskState.Running:
				if (TaskExecutionStartTime == default(DateTime))
				{
					TaskExecutionStartTime = utcNow;
				}
				break;
			case DarTaskState.Completed:
			case DarTaskState.Failed:
			case DarTaskState.Cancelled:
				TaskCompletionTime = utcNow;
				break;
			}
			PreviousTaskState = darTaskState;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DateTime TaskQueuedTime { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DateTime MinTaskScheduleTime { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DateTime TaskScheduledTime { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DateTime TaskExecutionStartTime { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DateTime TaskCompletionTime { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DateTime TaskLastExecutionTime { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public int TaskRetryTotalCount { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TimeSpan TaskRetryInterval { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public int TaskRetryCurrentCount { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TimeSpan TaskActualExecutionTime { get; set; }

	public string SerializedTaskData { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public object WorkloadContext { get; set; }

	public virtual TimeSpan DefaultMaxRunningTimeThreshold => TimeSpan.FromMinutes(12.0);

	protected DarTask()
	{
		Id = Guid.NewGuid().ToString();
	}

	public static bool IsTaskFinalState(DarTaskState darTaskState)
	{
		if (darTaskState != DarTaskState.Cancelled && darTaskState != DarTaskState.Completed)
		{
			return darTaskState == DarTaskState.Failed;
		}
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void InvokeTask(DarTaskManager darTaskManager)
	{
		DarTaskExecutionResult executionResult = DarTaskExecutionResult.Yielded;
		TaskLastExecutionStartTime = DateTime.UtcNow;
		try
		{
			darTaskManager.ExecutionLog.LogInformation("DarTask", TenantId, CorrelationId, $"Invoking task: {this}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTask0.ToString()));
			AddOrUpdateDiagnosticInfo(darTaskManager);
			darTaskManager.UpdateTaskState(this, DarTaskState.Running);
			if (SerializedTaskData != null && !RestoreStateFromSerializedData(darTaskManager))
			{
				darTaskManager.ExecutionLog.LogInformation("DarTask", TenantId, CorrelationId, $"Restoring state from serialized data returned false for task {this}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTask1.ToString()));
				executionResult = DarTaskExecutionResult.Failed;
			}
			else
			{
				executionResult = Execute(darTaskManager);
			}
		}
		catch (Exception exception)
		{
			executionResult = DarTaskExecutionResult.Failed;
			darTaskManager.ExecutionLog.LogError("DarTask", TenantId, CorrelationId, exception, $"Task: {this} threw exception.", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTask2.ToString()));
		}
		finally
		{
			TaskLastExecutionTime = DateTime.UtcNow;
			TaskActualExecutionTime += TaskLastExecutionTime.Subtract(TaskLastExecutionStartTime);
			DarTaskState darTaskState = GetTaskStateFromExecutionResult(darTaskManager, executionResult);
			if (IsTaskFinalState(darTaskState))
			{
				try
				{
					CompleteTask(darTaskManager);
				}
				catch (Exception exception2)
				{
					darTaskState = DarTaskState.Failed;
					darTaskManager.ExecutionLog.LogError("DarTask", TenantId, CorrelationId, exception2, $"Task: {this} completion code threw exception.", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTask7.ToString()));
				}
			}
			else
			{
				darTaskState = GetTaskStateFromContinuationSignal(darTaskManager, darTaskState);
			}
			OnExecuted(darTaskState);
			SaveStateToSerializedData(darTaskManager);
			darTaskManager.UpdateTaskState(this, darTaskState);
			darTaskManager.ExecutionLog.LogInformation("DarTask", TenantId, CorrelationId, $"Exiting task execution: {this}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTask3.ToString()));
		}
	}

	public override bool Equals(object obj)
	{
		if (!(obj is DarTask darTask))
		{
			return false;
		}
		return Id == darTask.Id;
	}

	public override int GetHashCode()
	{
		if (Id == null)
		{
			return 0;
		}
		return Id.GetHashCode();
	}

	public override string ToString()
	{
		return $"{TaskType} - {Id} - {TaskState}";
	}

	public virtual void SaveStateToSerializedData(DarTaskManager darTaskManager)
	{
	}

	public abstract DarTaskExecutionResult Execute(DarTaskManager darTaskManager);

	public virtual bool RestoreStateFromSerializedData(DarTaskManager darTaskManager)
	{
		return true;
	}

	public abstract void CompleteTask(DarTaskManager darTaskManager);

	internal bool ShouldContinue(DarTaskManager taskManager)
	{
		if (taskManager.ShouldContinue(this, out var additionalInformation) == DarTaskExecutionCommand.ContinueExecution)
		{
			if (!ShouldYield(taskManager))
			{
				return true;
			}
			taskManager.ServiceProvider.ExecutionLog.LogInformation("DarTask", null, CorrelationId, "Stopping processing because it's been running for a long time", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTask10.ToString()));
			return false;
		}
		taskManager.ServiceProvider.ExecutionLog.LogInformation("DarTask", null, CorrelationId, $"Stopping processing due to ShouldContinue: {additionalInformation}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTask6.ToString()));
		return false;
	}

	protected virtual void AddOrUpdateDiagnosticInfo(DarTaskManager darTaskManager)
	{
	}

	protected virtual void OnExecuted(DarTaskState executionState)
	{
	}

	private bool ShouldYield(DarTaskManager taskManager)
	{
		if (string.Compare(TaskType, "Common.TaskGenerator", StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			return false;
		}
		DarTaskAggregate darTaskAggregate = taskManager.ServiceProvider.DarTaskAggregateProvider.Find(TenantId, TaskType);
		if (darTaskAggregate == null)
		{
			taskManager.ServiceProvider.ExecutionLog.LogInformation("DarTask", null, CorrelationId, $"There is no task aggregate for task type {TaskType}.", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTask11.ToString()));
			return true;
		}
		TimeSpan timeSpan = darTaskAggregate.MaxRunningTime;
		if (timeSpan == TimeSpan.FromMinutes(0.0))
		{
			timeSpan = DefaultMaxRunningTimeThreshold;
		}
		if (TaskLastExecutionStartTime != DateTime.MinValue && DateTime.UtcNow.Subtract(TaskLastExecutionStartTime) >= timeSpan)
		{
			return true;
		}
		return false;
	}

	private DarTaskState GetTaskStateFromExecutionResult(DarTaskManager darTaskManager, DarTaskExecutionResult executionResult)
	{
		switch (executionResult)
		{
		case DarTaskExecutionResult.TransientError:
			TaskRetryCurrentCount++;
			if (TaskRetryCurrentCount == 1)
			{
				darTaskManager.ServiceProvider.PerformanceCounter.Increment("DAR Tasks Transient Failed");
			}
			if (TaskRetryCurrentCount > TaskRetryTotalCount)
			{
				darTaskManager.ExecutionLog.LogError("DarTask", TenantId, CorrelationId, null, $"{this} exceeded total retry count of {TaskRetryTotalCount}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTask4.ToString()));
				return DarTaskState.Failed;
			}
			MinTaskScheduleTime = DateTime.UtcNow.Add(TaskRetryInterval);
			return DarTaskState.Ready;
		case DarTaskExecutionResult.Failed:
			return DarTaskState.Failed;
		case DarTaskExecutionResult.Completed:
			return DarTaskState.Completed;
		case DarTaskExecutionResult.Yielded:
			return DarTaskState.Ready;
		case DarTaskExecutionResult.Paused:
			return DarTaskState.Paused;
		case DarTaskExecutionResult.Cancelled:
			return DarTaskState.Cancelled;
		default:
			return TaskState;
		}
	}

	private DarTaskState GetTaskStateFromContinuationSignal(DarTaskManager darTaskManager, DarTaskState curState)
	{
		if (IsTaskFinalState(curState) || curState == DarTaskState.Paused || curState == DarTaskState.Cancelled)
		{
			return curState;
		}
		string additionalInformation;
		return darTaskManager.ShouldContinue(this, out additionalInformation) switch
		{
			DarTaskExecutionCommand.PauseTask => DarTaskState.Paused, 
			DarTaskExecutionCommand.CancelTask => DarTaskState.Cancelled, 
			_ => curState, 
		};
	}
}
public abstract class DarTask<TStore> : DarTask
{
	private const string LoggingClientId = "DarTask";

	public TStore TaskData { get; set; }

	public override void SaveStateToSerializedData(DarTaskManager darTaskManager)
	{
		base.SerializedTaskData = ((TaskData != null) ? TaskData.ToJson() : null);
	}

	public override bool RestoreStateFromSerializedData(DarTaskManager darTaskManager)
	{
		if (string.IsNullOrEmpty(base.SerializedTaskData))
		{
			return true;
		}
		try
		{
			TaskData = JsonUtils.Deserialize<TStore>(base.SerializedTaskData);
			return true;
		}
		catch (Exception exception)
		{
			darTaskManager.ExecutionLog.LogError("DarTask", base.TenantId, CorrelationId, exception, $"Could not restore task state from string \"{base.SerializedTaskData}\"", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.DarTask5.ToString()));
			return false;
		}
	}
}
