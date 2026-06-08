using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPPerfCounterProvider : PerfCounterProvider
{
	private readonly int perfHandle;

	private static readonly Dictionary<string, PCID> perfCounterTable = new Dictionary<string, PCID>
	{
		{
			"Total Processing Time Per Sync Request",
			PCID.TotalProcessingTimePerSyncRequest
		},
		{
			"Total Processing Time Per Sync Request Base",
			PCID.TotalProcessingTimePerSyncRequestBase
		},
		{
			"Execution Delay Time Per Sync Request",
			PCID.ExecutionDelayTimePerSyncRequest
		},
		{
			"Execution Delay Time Per Sync Request Base",
			PCID.ExecutionDelayTimePerSyncRequestBase
		},
		{
			"Initialization Time Per Sync Request",
			PCID.InitializationTimePerSyncRequest
		},
		{
			"Initialization Time Per Sync Request Base",
			PCID.InitializationTimePerSyncRequestBase
		},
		{
			"TenantInfo Processing Time Per Sync Request",
			PCID.TenantInfoProcessingTimePerSyncRequest
		},
		{
			"TenantInfo Processing Time Per Sync Request Base",
			PCID.TenantInfoProcessingTimePerSyncRequestBase
		},
		{
			"Persistent Queue Processing Time Per Sync Request",
			PCID.PersistentQueueProcessingTimePerSyncRequest
		},
		{
			"Persistent Queue Processing Time Per Sync Request Base",
			PCID.PersistentQueueProcessingTimePerSyncRequestBase
		},
		{
			"Processed Sync Request Number Per Second",
			PCID.ProcessedSyncRequestNumberPerSecond
		},
		{
			"Processed Sync Request Number",
			PCID.ProcessedSyncRequestNumber
		},
		{
			"Successful Sync Request Number Per Second",
			PCID.SuccessfulSyncRequestNumberPerSecond
		},
		{
			"Successful Sync Request Number",
			PCID.SuccessfulSyncRequestNumber
		},
		{
			"Policy Sync Ws Call Transient Error Number Per Second",
			PCID.PolicySyncWsCallTransientErrorNumberPerSecond
		},
		{
			"Policy Sync Ws Call Transient Error Number",
			PCID.PolicySyncWsCallTransientErrorNumber
		},
		{
			"Policy Sync CrudMgr Transient Error Number Per Second",
			PCID.PolicySyncCrudMgrTransientErrorNumberPerSecond
		},
		{
			"Policy Sync CrudMgr Transient Error Number",
			PCID.PolicySyncCrudMgrTransientErrorNumber
		},
		{
			"Policy Sync Ws Call Permanent Error Number Per Second",
			PCID.PolicySyncWsCallPermanentErrorNumberPerSecond
		},
		{
			"Policy Sync Ws Call Permanent Error Number",
			PCID.PolicySyncWsCallPermanentErrorNumber
		},
		{
			"Policy Sync CrudMgr Permanent Error Number Per Second",
			PCID.PolicySyncCrudMgrPermanentErrorNumberPerSecond
		},
		{
			"Policy Sync CrudMgr Permanent Error Number",
			PCID.PolicySyncCrudMgrPermanentErrorNumber
		},
		{
			"Status Update Permanent Error Number Per Second",
			PCID.StatusUpdatePermanentErrorNumberPerSecond
		},
		{
			"Status Update Permanent Error Number",
			PCID.StatusUpdatePermanentErrorNumber
		},
		{
			"Sync Request Retry Number Per Second",
			PCID.SyncRequestRetryNumberPerSecond
		},
		{
			"Sync Request Retry Number",
			PCID.SyncRequestRetryNumber
		},
		{
			"Ws Call Number Per Sync Request",
			PCID.WsCallNumberPerSyncRequest
		},
		{
			"Ws Call Number Per Sync Request Base",
			PCID.WsCallNumberPerSyncRequestBase
		},
		{
			"Tenant Number Per Sync Request",
			PCID.TenantNumberPerSyncRequest
		},
		{
			"Tenant Number Per Sync Request Base",
			PCID.TenantNumberPerSyncRequestBase
		},
		{
			"Object Number Per Sync Request",
			PCID.ObjectNumberPerSyncRequest
		},
		{
			"Object Number Per Sync Request Base",
			PCID.ObjectNumberPerSyncRequestBase
		},
		{
			PerfCounters.PolicyObjectWsPerfCounters[ConfigurationObjectType.Policy].Key,
			PCID.WsCallTimeForPolicyPerSyncRequest
		},
		{
			PerfCounters.PolicyObjectWsPerfCounters[ConfigurationObjectType.Policy].Value,
			PCID.WsCallTimeForPolicyPerSyncRequestBase
		},
		{
			PerfCounters.PolicyObjectWsPerfCounters[ConfigurationObjectType.Rule].Key,
			PCID.WsCallTimeForRulePerSyncRequest
		},
		{
			PerfCounters.PolicyObjectWsPerfCounters[ConfigurationObjectType.Rule].Value,
			PCID.WsCallTimeForRulePerSyncRequestBase
		},
		{
			PerfCounters.PolicyObjectWsPerfCounters[ConfigurationObjectType.Binding].Key,
			PCID.WsCallTimeForBindingPerSyncRequest
		},
		{
			PerfCounters.PolicyObjectWsPerfCounters[ConfigurationObjectType.Binding].Value,
			PCID.WsCallTimeForBindingPerSyncRequestBase
		},
		{
			PerfCounters.PolicyObjectWsPerfCounters[ConfigurationObjectType.Association].Key,
			PCID.WsCallTimeForAssociationPerSyncRequest
		},
		{
			PerfCounters.PolicyObjectWsPerfCounters[ConfigurationObjectType.Association].Value,
			PCID.WsCallTimeForAssociationPerSyncRequestBase
		},
		{
			PerfCounters.PolicyObjectCrudMgrPerfCounters[ConfigurationObjectType.Policy].Key,
			PCID.CrudMgrTimeForPolicyPerSyncRequest
		},
		{
			PerfCounters.PolicyObjectCrudMgrPerfCounters[ConfigurationObjectType.Policy].Value,
			PCID.CrudMgrTimeForPolicyPerSyncRequestBase
		},
		{
			PerfCounters.PolicyObjectCrudMgrPerfCounters[ConfigurationObjectType.Rule].Key,
			PCID.CrudMgrTimeForRulePerSyncRequest
		},
		{
			PerfCounters.PolicyObjectCrudMgrPerfCounters[ConfigurationObjectType.Rule].Value,
			PCID.CrudMgrTimeForRulePerSyncRequestBase
		},
		{
			PerfCounters.PolicyObjectCrudMgrPerfCounters[ConfigurationObjectType.Binding].Key,
			PCID.CrudMgrTimeForBindingPerSyncRequest
		},
		{
			PerfCounters.PolicyObjectCrudMgrPerfCounters[ConfigurationObjectType.Binding].Value,
			PCID.CrudMgrTimeForBindingPerSyncRequestBase
		},
		{
			PerfCounters.PolicyObjectCrudMgrPerfCounters[ConfigurationObjectType.Association].Key,
			PCID.CrudMgrTimeForAssociationPerSyncRequest
		},
		{
			PerfCounters.PolicyObjectCrudMgrPerfCounters[ConfigurationObjectType.Association].Value,
			PCID.CrudMgrTimeForAssociationPerSyncRequestBase
		},
		{
			"DAR Task Average Duration",
			PCID.DlcDarAverageTaskDuration
		},
		{
			"DAR Task Average Duration Base",
			PCID.DlcDarAverageTaskDurationBase
		},
		{
			"DAR Task Average Queue Duration",
			PCID.DlcDarAverageQueueTaskDuration
		},
		{
			"DAR Task Average Queue Duration Base",
			PCID.DlcDarAverageQueueDurationBase
		},
		{
			"DAR Task Average Execution Duration",
			PCID.DlcDarAverageTaskExecutionDuration
		},
		{
			"DAR Task Average Execution Duration Base",
			PCID.DlcDarAverageTaskExecutionDurationBase
		},
		{
			"DAR Task Average Actual Execution Duration",
			PCID.DlcDarAverageTaskActualExecutionDuration
		},
		{
			"DAR Task Average Actual Execution Duration Base",
			PCID.DlcDarAverageTaskActualExecutionDurationBase
		},
		{
			"DAR Tasks In State Cancelled",
			PCID.DlcDarTaskStateCancelled
		},
		{
			"DAR Tasks In State Completed",
			PCID.DlcDarTaskStateCompleted
		},
		{
			"DAR Tasks In State Failed",
			PCID.DlcDarTaskStateFailed
		},
		{
			"DAR Tasks In State Ready",
			PCID.DlcDarTaskStateReady
		},
		{
			"DAR Tasks In State Running",
			PCID.DlcDarTaskStateRunning
		},
		{
			"DAR Tasks Transient Failed",
			PCID.DlcDarTasksTransientFailed
		},
		{
			"Dlp Periodic Task Internal Execution Cycles",
			PCID.DlpPeriodicTaskInternalExecutionNumber
		},
		{
			"Dlp Periodic Task Internal Errors",
			PCID.DlpPeriodicTaskInternalErrorNumber
		},
		{
			"Dlp Periodic Task Internal Success Rate",
			PCID.DlpPeriodicTaskInternalSuccessRate
		},
		{
			"Dlp Periodic Task Internal Success Rate Base",
			PCID.DlpPeriodicTaskInternalSuccessRateBase
		},
		{
			"Average Dlp Periodic Task Internal Processing Time/task",
			PCID.DlpPeriodicInternalProcessingTimePerTask
		},
		{
			"Average Dlp Periodic Task Internal Processing Time/task Base",
			PCID.DlpPeriodicInternalProcessingTimePerTaskBase
		},
		{
			"Dlp Periodic Task Loaded Policy Number",
			PCID.DlpPeriodicTaskLoadedPolicyNumber
		},
		{
			"Dlp Periodic Task Processed Policy Number",
			PCID.DlpPeriodicTaskProcessedPolicyNumber
		},
		{
			"Dlp Periodic Task Loaded Rule Number",
			PCID.DlpPeriodicTaskLoadedRuleNumber
		},
		{
			"Dlp Periodic Task Processed Rule Number",
			PCID.DlpPeriodicTaskProcessedRuleNumber
		},
		{
			"Dlp Sync Update Task Internal Execution Cycles",
			PCID.DlpSyncUpdateTaskInternalExecutionNumber
		},
		{
			"Dlp Sync Update Task Internal Errors",
			PCID.DlpSyncUpdateTaskInternalErrorNumber
		},
		{
			"Dlp Sync Update Task Internal Success Rate",
			PCID.DlpSyncUpdateTaskInternalSuccessRate
		},
		{
			"Dlp Sync Update Task Internal Success Rate Base",
			PCID.DlpSyncUpdateTaskInternalSuccessRateBase
		},
		{
			"Average Dlp Sync Update Task Internal Processing Time/task",
			PCID.DlpSyncUpdateInternalProcessingTimePerTask
		},
		{
			"Average Dlp Sync Update Task Internal Processing Time/task Base",
			PCID.DlpSyncUpdateInternalProcessingTimePerTaskBase
		},
		{
			"Task Generator Internal Execution Cycles",
			PCID.TaskGeneratorInternalExecutionNumber
		},
		{
			"Task Generator Internal Errors",
			PCID.TaskGeneratorInternalErrorNumber
		},
		{
			"Task Generator Internal Success Rate",
			PCID.TaskGeneratorInternalSuccessRate
		},
		{
			"Task Generator Internal Success Rate Base",
			PCID.TaskGeneratorInternalSuccessRateBase
		},
		{
			"Average Task Generator Internal Processing Time/task",
			PCID.TaskGeneratorInternalProcessingTimePerTask
		},
		{
			"Average Task Generator Internal Processing Time/task Base",
			PCID.TaskGeneratorInternalProcessingTimePerTaskBase
		},
		{
			"Items Processed by DLP",
			PCID.DlpProcessedItemNumber
		},
		{
			"Items Successfully Processed by DLP",
			PCID.DlpProcessedItemSuccessNumber
		},
		{
			"Items Failed to Be Processed by DLP",
			PCID.DlpProcessedItemErrorNumber
		},
		{
			"Items Skipped by DLP Processing",
			PCID.DlpSkippedItemNumber
		},
		{
			"Average Dlp Processing Time/item",
			PCID.DlpProcessingTimePerItem
		},
		{
			"Average Dlp Processing Time/item Base",
			PCID.DlpProcessingTimePerItemBase
		},
		{
			"Dlp Actions Applied",
			PCID.DlpActionApplicationNumber
		},
		{
			"Dlp Actions Applied/sec",
			PCID.DlpActionApplicationNumberPerSecond
		},
		{
			"Dlp Actions Undone",
			PCID.DlpActionUndoneNumber
		},
		{
			"Dlp Actions Undone/sec",
			PCID.DlpActionUndoneNumberPerSecond
		},
		{
			"Average Time Elapsed before Policy Application Happens/item",
			PCID.DlpPolicyApplicationLatency
		},
		{
			"Average Time Elapsed before Policy Application Happens/item Base",
			PCID.DlpPolicyApplicationLatencyBase
		},
		{
			"Attempted Sync Calls Per Second",
			PCID.FileSyncAttemptedSyncCallsPerSecond
		},
		{
			"Completed Sync Calls Per Second",
			PCID.FileSyncCompletedSyncCallsPerSecond
		},
		{
			"Data Persisting Call Latency in Ticks",
			PCID.FileSyncDataPersistingCallLatencyInTicks
		},
		{
			"Data Persisting Call Latency in Ticks Base",
			PCID.FileSyncDataPersistingCallLatencyInTicksBase
		},
		{
			"Data Persisting Calls Attempted",
			PCID.FileSyncDataPersistingCallsAttempted
		},
		{
			"Data Persisting Calls Failed",
			PCID.FileSyncDataPersistingCallsFailed
		},
		{
			"Data Persisting Calls Succeeded",
			PCID.FileSyncDataPersistingCallsSucceeded
		},
		{
			"Sync Errors Per Second",
			PCID.FileSyncSyncErrorsPerSecond
		},
		{
			"Web Service Call Latency in Ticks",
			PCID.FileSyncWebServiceCallLatencyinTicks
		},
		{
			"Web Service Call Latency in Ticks Base",
			PCID.FileSyncWebServiceCallLatencyinTicksBase
		},
		{
			"Web Service Sync Calls Attempted",
			PCID.FileSyncWebServiceSyncCallsAttempted
		},
		{
			"Web Service Sync Calls Failed",
			PCID.FileSyncWebServiceSyncCallsFailed
		},
		{
			"Web Service Sync Calls Succeeded",
			PCID.FileSyncWebServiceSyncCallsSucceeded
		}
	};

	private static readonly object lockObject = new object();

	private static PerfmonManager perfmonManager;

	private static PerfmonManager PerfmonManager
	{
		get
		{
			if (perfmonManager == null)
			{
				lock (lockObject)
				{
					if (perfmonManager == null)
					{
						perfmonManager = new PerfmonManager(POID.UPSyncInstance_Obj);
					}
				}
			}
			return perfmonManager;
		}
	}

	public SPPerfCounterProvider(string perfMonInstanceName, Guid perfMonInstanceId)
	{
		int num = PerfmonManager.PerfmonGetInstance(perfMonInstanceId);
		if (num <= 0)
		{
			num = PerfmonManager.PerfmonInstanceCreate(perfMonInstanceName, perfMonInstanceId);
		}
		perfHandle = num;
	}

	public static void ClosePerfmonInstance(Guid perfMonInstanceId)
	{
		PerfmonManager.PerfmonInstanceClose(perfMonInstanceId);
	}

	public override long GetValue(string counterName)
	{
		CheckCounterNameOrThrow(counterName);
		PCID pcid = perfCounterTable[counterName];
		ULS.PerfmonQueryHandle hQueryHandle = ULS.PerfmonOpenQuery(pcid, perfHandle);
		ULS.PerfmonGetLongValue(hQueryHandle, out var value);
		return value;
	}

	public override void Increment(string counterName)
	{
		CheckCounterNameOrThrow(counterName);
		PCID pcid = perfCounterTable[counterName];
		ULS.PerfmonInstanceIncrement(perfHandle, pcid, 1L);
	}

	public override void Increment(string counterName, string baseCounterName)
	{
		CheckCounterNameOrThrow(counterName);
		CheckCounterNameOrThrow(baseCounterName);
		PCID pcid = perfCounterTable[counterName];
		PCID pcid2 = perfCounterTable[baseCounterName];
		ULS.PerfmonInstanceIncrement(perfHandle, pcid, 1L);
		ULS.PerfmonInstanceIncrement(perfHandle, pcid2, 1L);
	}

	public override void IncrementBy(string counterName, long incrementValue)
	{
		CheckCounterNameOrThrow(counterName);
		PCID pcid = perfCounterTable[counterName];
		ULS.PerfmonInstanceIncrement(perfHandle, pcid, incrementValue);
	}

	public override void IncrementBy(string counterName, long incrementValue, string baseCounterName)
	{
		CheckCounterNameOrThrow(counterName);
		CheckCounterNameOrThrow(baseCounterName);
		PCID pcid = perfCounterTable[counterName];
		PCID pcid2 = perfCounterTable[baseCounterName];
		ULS.PerfmonInstanceIncrement(perfHandle, pcid, incrementValue);
		ULS.PerfmonInstanceIncrement(perfHandle, pcid2, 1L);
	}

	private static void CheckCounterNameOrThrow(string counterName)
	{
		if (!perfCounterTable.ContainsKey(counterName))
		{
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, "Cannot find counter '{0}' in Perf Counter Table. Please make sure the counter was added to the table.", new object[1] { counterName }));
		}
	}
}
