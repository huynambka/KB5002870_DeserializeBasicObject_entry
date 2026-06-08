using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.Monitor;

public static class PerfCounters
{
	public const string RecommendedCategoryName = "MSUnified Compliance Sync";

	public const string TotalProcessingTimePerSyncRequest = "Total Processing Time Per Sync Request";

	public const string TotalProcessingTimePerSyncRequestBase = "Total Processing Time Per Sync Request Base";

	public const string ExecutionDelayTimePerSyncRequest = "Execution Delay Time Per Sync Request";

	public const string ExecutionDelayTimePerSyncRequestBase = "Execution Delay Time Per Sync Request Base";

	public const string InitializationTimePerSyncRequest = "Initialization Time Per Sync Request";

	public const string InitializationTimePerSyncRequestBase = "Initialization Time Per Sync Request Base";

	public const string TenantInfoProcessingTimePerSyncRequest = "TenantInfo Processing Time Per Sync Request";

	public const string TenantInfoProcessingTimePerSyncRequestBase = "TenantInfo Processing Time Per Sync Request Base";

	public const string PersistentQueueProcessingTimePerSyncRequest = "Persistent Queue Processing Time Per Sync Request";

	public const string PersistentQueueProcessingTimePerSyncRequestBase = "Persistent Queue Processing Time Per Sync Request Base";

	public const string ProcessedSyncRequestNumberPerSecond = "Processed Sync Request Number Per Second";

	public const string ProcessedSyncRequestNumber = "Processed Sync Request Number";

	public const string SuccessfulSyncRequestNumberPerSecond = "Successful Sync Request Number Per Second";

	public const string SuccessfulSyncRequestNumber = "Successful Sync Request Number";

	public const string PolicySyncWsCallTransientErrorNumberPerSecond = "Policy Sync Ws Call Transient Error Number Per Second";

	public const string PolicySyncWsCallTransientErrorNumber = "Policy Sync Ws Call Transient Error Number";

	public const string PolicySyncCrudMgrTransientErrorNumberPerSecond = "Policy Sync CrudMgr Transient Error Number Per Second";

	public const string PolicySyncCrudMgrTransientErrorNumber = "Policy Sync CrudMgr Transient Error Number";

	public const string PolicySyncWsCallPermanentErrorNumberPerSecond = "Policy Sync Ws Call Permanent Error Number Per Second";

	public const string PolicySyncWsCallPermanentErrorNumber = "Policy Sync Ws Call Permanent Error Number";

	public const string PolicySyncCrudMgrPermanentErrorNumberPerSecond = "Policy Sync CrudMgr Permanent Error Number Per Second";

	public const string PolicySyncCrudMgrPermanentErrorNumber = "Policy Sync CrudMgr Permanent Error Number";

	public const string StatusUpdatePermanentErrorNumberPerSecond = "Status Update Permanent Error Number Per Second";

	public const string StatusUpdatePermanentErrorNumber = "Status Update Permanent Error Number";

	public const string SyncRequestRetryNumberPerSecond = "Sync Request Retry Number Per Second";

	public const string SyncRequestRetryNumber = "Sync Request Retry Number";

	public const string WsCallNumberPerSyncRequest = "Ws Call Number Per Sync Request";

	public const string WsCallNumberPerSyncRequestBase = "Ws Call Number Per Sync Request Base";

	public const string TenantNumberPerSyncRequest = "Tenant Number Per Sync Request";

	public const string TenantNumberPerSyncRequestBase = "Tenant Number Per Sync Request Base";

	public const string ObjectNumberPerSyncRequest = "Object Number Per Sync Request";

	public const string ObjectNumberPerSyncRequestBase = "Object Number Per Sync Request Base";

	public const string DlpPeriodicTaskInternalExecutionNumber = "Dlp Periodic Task Internal Execution Cycles";

	public const string DlpPeriodicTaskInternalErrorNumber = "Dlp Periodic Task Internal Errors";

	public const string DlpPeriodicTaskInternalSuccessRate = "Dlp Periodic Task Internal Success Rate";

	public const string DlpPeriodicTaskInternalSuccessRateBase = "Dlp Periodic Task Internal Success Rate Base";

	public const string DlpPeriodicInternalProcessingTimePerTask = "Average Dlp Periodic Task Internal Processing Time/task";

	public const string DlpPeriodicInternalProcessingTimePerTaskBase = "Average Dlp Periodic Task Internal Processing Time/task Base";

	public const string DlpPeriodicTaskLoadedPolicyNumber = "Dlp Periodic Task Loaded Policy Number";

	public const string DlpPeriodicTaskProcessedPolicyNumber = "Dlp Periodic Task Processed Policy Number";

	public const string DlpPeriodicTaskLoadedRuleNumber = "Dlp Periodic Task Loaded Rule Number";

	public const string DlpPeriodicTaskProcessedRuleNumber = "Dlp Periodic Task Processed Rule Number";

	public const string DlpSyncUpdateTaskInternalExecutionNumber = "Dlp Sync Update Task Internal Execution Cycles";

	public const string DlpSyncUpdateTaskInternalErrorNumber = "Dlp Sync Update Task Internal Errors";

	public const string DlpSyncUpdateTaskInternalSuccessRate = "Dlp Sync Update Task Internal Success Rate";

	public const string DlpSyncUpdateTaskInternalSuccessRateBase = "Dlp Sync Update Task Internal Success Rate Base";

	public const string DlpSyncUpdateInternalProcessingTimePerTask = "Average Dlp Sync Update Task Internal Processing Time/task";

	public const string DlpSyncUpdateInternalProcessingTimePerTaskBase = "Average Dlp Sync Update Task Internal Processing Time/task Base";

	public const string TaskGeneratorInternalExecutionNumber = "Task Generator Internal Execution Cycles";

	public const string TaskGeneratorInternalErrorNumber = "Task Generator Internal Errors";

	public const string TaskGeneratorInternalSuccessRate = "Task Generator Internal Success Rate";

	public const string TaskGeneratorInternalSuccessRateBase = "Task Generator Internal Success Rate Base";

	public const string TaskGeneratorInternalProcessingTimePerTask = "Average Task Generator Internal Processing Time/task";

	public const string TaskGeneratorInternalProcessingTimePerTaskBase = "Average Task Generator Internal Processing Time/task Base";

	public const string DlpProcessedItemNumber = "Items Processed by DLP";

	public const string DlpProcessedItemSuccessNumber = "Items Successfully Processed by DLP";

	public const string DlpProcessedItemErrorNumber = "Items Failed to Be Processed by DLP";

	public const string DlpSkippedItemNumber = "Items Skipped by DLP Processing";

	public const string DlpProcessingTimePerItem = "Average Dlp Processing Time/item";

	public const string DlpProcessingTimePerItemBase = "Average Dlp Processing Time/item Base";

	public const string DlpPolicyApplicationLatency = "Average Time Elapsed before Policy Application Happens/item";

	public const string DlpPolicyApplicationLatencyBase = "Average Time Elapsed before Policy Application Happens/item Base";

	public const string DlpActionApplicationNumber = "Dlp Actions Applied";

	public const string DlpActionApplicationNumberPerSecond = "Dlp Actions Applied/sec";

	public const string DlpActionUndoneNumber = "Dlp Actions Undone";

	public const string DlpActionUndoneNumberPerSecond = "Dlp Actions Undone/sec";

	public const string DarTasksTransientFailed = "DAR Tasks Transient Failed";

	public const string DarTasksInStateReady = "DAR Tasks In State Ready";

	public const string DarTasksInStatePaused = "DAR Tasks In State Paused";

	public const string DarTasksInStateRunning = "DAR Tasks In State Running";

	public const string DarTasksInStateCompleted = "DAR Tasks In State Completed";

	public const string DarTasksInStateFailed = "DAR Tasks In State Failed";

	public const string DarTasksInStateCancelled = "DAR Tasks In State Cancelled";

	public const string DarTaskAverageDuration = "DAR Task Average Duration";

	public const string DarTaskAverageQueueDuration = "DAR Task Average Queue Duration";

	public const string DarTaskAverageExecutionDuration = "DAR Task Average Execution Duration";

	public const string DarTaskAverageActualExecutionDuration = "DAR Task Average Actual Execution Duration";

	public const string DarTaskAverageDurationBase = "DAR Task Average Duration Base";

	public const string DarTaskAverageQueueDurationBase = "DAR Task Average Queue Duration Base";

	public const string DarTaskAverageExecutionDurationBase = "DAR Task Average Execution Duration Base";

	public const string DarTaskAverageActualExecutionDurationBase = "DAR Task Average Actual Execution Duration Base";

	private static Dictionary<ConfigurationObjectType, KeyValuePair<string, string>> policyObjectWsPerfCounters = new Dictionary<ConfigurationObjectType, KeyValuePair<string, string>>
	{
		{
			ConfigurationObjectType.Policy,
			new KeyValuePair<string, string>("Ws Call Time For Policy Per Sync Request", "Ws Call Time For Policy Per Sync Request Base")
		},
		{
			ConfigurationObjectType.Rule,
			new KeyValuePair<string, string>("Ws Call Time For Rule Per Sync Request", "Ws Call Time For Rule Per Sync Request Base")
		},
		{
			ConfigurationObjectType.Binding,
			new KeyValuePair<string, string>("Ws Call Time For Binding Per Sync Request", "Ws Call Time For Binding Per Sync Request Base")
		},
		{
			ConfigurationObjectType.Association,
			new KeyValuePair<string, string>("Ws Call Time For Association Per Sync Request", "Ws Call Time For Association Per Sync Request Base")
		}
	};

	private static Dictionary<ConfigurationObjectType, KeyValuePair<string, string>> policyObjectCrudMgrPerfCounters = new Dictionary<ConfigurationObjectType, KeyValuePair<string, string>>
	{
		{
			ConfigurationObjectType.Policy,
			new KeyValuePair<string, string>("CrudMgr Time For Policy Per Sync Request", "CrudMgr Time For Policy Per Sync Request Base")
		},
		{
			ConfigurationObjectType.Rule,
			new KeyValuePair<string, string>("CrudMgr Time For Rule Per Sync Request", "CrudMgr Time For Rule Per Sync Request Base")
		},
		{
			ConfigurationObjectType.Binding,
			new KeyValuePair<string, string>("CrudMgr Time For Binding Per Sync Request", "CrudMgr Time For Binding Per Sync Request Base")
		},
		{
			ConfigurationObjectType.Association,
			new KeyValuePair<string, string>("CrudMgr Time For Association Per Sync Request", "CrudMgr Time For Association Per Sync Request Base")
		}
	};

	public static Dictionary<ConfigurationObjectType, KeyValuePair<string, string>> PolicyObjectWsPerfCounters => policyObjectWsPerfCounters;

	public static Dictionary<ConfigurationObjectType, KeyValuePair<string, string>> PolicyObjectCrudMgrPerfCounters => policyObjectCrudMgrPerfCounters;
}
