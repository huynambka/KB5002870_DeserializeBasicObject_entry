using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.Monitor;

public sealed class PolicyApplicationMonitorManager
{
	internal sealed class PolicyApplicationErrorInfo
	{
		public bool HasError { get; private set; }

		public MonitorErrorType ErrorType { get; private set; }

		public Exception Exception { get; private set; }

		public string ErrorContextInfo { get; private set; }

		public void Reset()
		{
			HasError = false;
		}

		public void SetError(MonitorErrorType errorType, Exception exception, string errorContextInfo)
		{
			HasError = true;
			ErrorType = errorType;
			Exception = exception;
			ErrorContextInfo = errorContextInfo;
		}
	}

	private static readonly Dictionary<MonitorTaskType, OnTaskEndMonitorDelegate> TaskEndDelegateTable = new Dictionary<MonitorTaskType, OnTaskEndMonitorDelegate>
	{
		{
			MonitorTaskType.DlpPeriodicTask,
			DlpPolicyApplicationMonitor.OnTaskEndPeriodicTask
		},
		{
			MonitorTaskType.DlpSyncUpdateTask,
			DlpPolicyApplicationMonitor.OnTaskEndSyncUpdateTask
		},
		{
			MonitorTaskType.TaskGenerator,
			TaskGeneratorMonitor.OnTaskEndTaskGenerator
		}
	};

	private static readonly Dictionary<MonitorTaskType, OnTaskErrorMonitorDelegate> TaskErrorDelegateTable = new Dictionary<MonitorTaskType, OnTaskErrorMonitorDelegate>
	{
		{
			MonitorTaskType.DlpPeriodicTask,
			DlpPolicyApplicationMonitor.OnTaskErrorDar
		},
		{
			MonitorTaskType.DlpSyncUpdateTask,
			DlpPolicyApplicationMonitor.OnTaskErrorDar
		},
		{
			MonitorTaskType.TaskGenerator,
			TaskGeneratorMonitor.OnTaskErrorDar
		}
	};

	private static readonly Dictionary<MonitorTaskType, OnItemProcessingEndMonitorDelegate> ItemProcessingEndDelegateTable = new Dictionary<MonitorTaskType, OnItemProcessingEndMonitorDelegate>
	{
		{
			MonitorTaskType.DlpPeriodicTask,
			DlpPolicyApplicationMonitor.DarOnItemProcessingEnd
		},
		{
			MonitorTaskType.DlpSyncUpdateTask,
			DlpPolicyApplicationMonitor.DarOnItemProcessingEnd
		}
	};

	private static readonly Dictionary<MonitorTaskType, OnItemProcessingSkippedMonitorDelegate> ItemProcessingSkippedDelegateTable = new Dictionary<MonitorTaskType, OnItemProcessingSkippedMonitorDelegate>
	{
		{
			MonitorTaskType.DlpPeriodicTask,
			DlpPolicyApplicationMonitor.DarOnItemProcessingSkipped
		},
		{
			MonitorTaskType.DlpSyncUpdateTask,
			DlpPolicyApplicationMonitor.DarOnItemProcessingSkipped
		}
	};

	private static readonly Dictionary<MonitorTaskType, OnActionAppliedMonitorDelegate> ActionAppliedDelegateTable = new Dictionary<MonitorTaskType, OnActionAppliedMonitorDelegate>
	{
		{
			MonitorTaskType.DlpPeriodicTask,
			DlpPolicyApplicationMonitor.DarOnActionApplied
		},
		{
			MonitorTaskType.DlpSyncUpdateTask,
			DlpPolicyApplicationMonitor.DarOnActionApplied
		}
	};

	private readonly Func<TimeSpan, TimeSpan> getLatencyValueDelegate;

	internal PerfCounterProvider PerfCounterProvider { get; set; }

	internal IMonitoringNotification AlertProvider { get; set; }

	internal MonitorTaskType TaskType { get; set; }

	internal DateTime TaskStartTimeUtc { get; set; }

	internal DateTime ItemProcessingStartTimeUtc { get; set; }

	internal int ItemProcessingFailures { get; set; }

	internal int ItemsProcessed { get; set; }

	internal PolicyApplicationErrorInfo TaskErrorInfo { get; set; }

	internal PolicyApplicationErrorInfo ItemProcessingErrorInfo { get; set; }

	internal string TenantId { get; set; }

	internal string TaskId { get; set; }

	public PolicyApplicationMonitorManager(MonitorTaskType taskType, PerfCounterProvider perfCounterProvider, IMonitoringNotification alertProvider, string tenantId)
		: this(taskType, perfCounterProvider, alertProvider, tenantId, null, null)
	{
	}

	public PolicyApplicationMonitorManager(MonitorTaskType taskType, PerfCounterProvider perfCounterProvider, IMonitoringNotification alertProvider, string tenantId, string taskId)
		: this(taskType, perfCounterProvider, alertProvider, tenantId, taskId, null)
	{
	}

	internal PolicyApplicationMonitorManager(MonitorTaskType taskType, PerfCounterProvider perfCounterProvider, IMonitoringNotification alertProvider, string tenantId, string taskId, Func<TimeSpan, TimeSpan> getLatencyValueDelegate)
	{
		ArgumentValidator.ThrowIfNull("perfCounterProvider", perfCounterProvider);
		ArgumentValidator.ThrowIfNull("alertProvider", alertProvider);
		TaskType = taskType;
		PerfCounterProvider = perfCounterProvider;
		AlertProvider = alertProvider;
		TenantId = tenantId;
		TaskId = taskId;
		this.getLatencyValueDelegate = getLatencyValueDelegate;
		TaskErrorInfo = new PolicyApplicationErrorInfo();
		ItemProcessingErrorInfo = new PolicyApplicationErrorInfo();
	}

	public void MarkTaskStart()
	{
		TaskErrorInfo.Reset();
		ItemProcessingErrorInfo.Reset();
		TaskStartTimeUtc = DateTime.UtcNow;
		ItemsProcessed = 0;
		ItemProcessingFailures = 0;
	}

	public void MarkTaskEnd()
	{
		if (TaskEndDelegateTable.ContainsKey(TaskType))
		{
			TaskEndDelegateTable[TaskType](this);
		}
	}

	public void MarkTaskError(MonitorErrorType errorType, Exception exception)
	{
		MarkTaskError(errorType, exception, null);
	}

	public void MarkTaskError(MonitorErrorType errorType, Exception exception, string contextInfo)
	{
		TaskErrorInfo.SetError(errorType, exception, contextInfo);
		if (TaskErrorDelegateTable.ContainsKey(TaskType))
		{
			TaskErrorDelegateTable[TaskType](this);
		}
	}

	public void MarkItemProcessingStart()
	{
		ItemProcessingErrorInfo.Reset();
		ItemProcessingStartTimeUtc = DateTime.UtcNow;
	}

	public void MarkItemProcessingEnd()
	{
		ItemsProcessed++;
		if (ItemProcessingEndDelegateTable.ContainsKey(TaskType))
		{
			ItemProcessingEndDelegateTable[TaskType](this);
		}
	}

	public void MarkItemProcessingError(Exception exception)
	{
		ItemProcessingErrorInfo.SetError(MonitorErrorType.ItemProcessingError, exception, null);
		ItemProcessingFailures++;
	}

	public void MarkItemProcessingSkipped()
	{
		if (ItemProcessingSkippedDelegateTable.ContainsKey(TaskType))
		{
			ItemProcessingSkippedDelegateTable[TaskType](this);
		}
	}

	public void MarkActionApplied(bool isApply)
	{
		if (ActionAppliedDelegateTable.ContainsKey(TaskType))
		{
			ActionAppliedDelegateTable[TaskType](this, isApply);
		}
	}

	internal string ConstructMonitorGenericContextInfo()
	{
		return $"GenericContext:Timestamp={DateTime.UtcNow};TenantId={TenantId};\r\nTaskType={TaskType};TaskId={TaskId};";
	}

	internal TimeSpan GetLatencyValue(TimeSpan latency)
	{
		if (getLatencyValueDelegate == null)
		{
			return latency;
		}
		return getLatencyValueDelegate(latency);
	}
}
