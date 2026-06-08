using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal class SyncMonitorEventTracker
{
	private readonly int tryCount;

	private readonly TimeSpan policySyncLSA;

	private readonly string tenantId;

	private readonly string notificationId;

	private readonly DateTime firstNotificationArriveUtc;

	private readonly DateTime lastNotificationArriveUtc;

	private readonly DateTime currentWorkItemScheduleUtc;

	private readonly IMonitoringNotification monitorProvider;

	private readonly PerfCounterProvider perfCounterProvider;

	private readonly IEnumerable<SyncAgentExceptionBase> errors;

	private readonly Func<TimeSpan, TimeSpan> getLatencyValueDelegate;

	internal Dictionary<ConfigurationObjectType, PolicySyncLatencyInformation> ObjectSyncLatencyTable { get; private set; }

	internal Dictionary<ConfigurationObjectType, Dictionary<LatencyType, DateTime>> ObjectSyncStartTimeTable { get; private set; }

	internal Dictionary<LatencyType, KeyValuePair<DateTime, TimeSpan>> NonObjectSyncLatencyTable { get; private set; }

	internal Dictionary<Guid, PolicySyncFailureInformation> TransientFailuresTable { get; private set; }

	internal Dictionary<Guid, PolicySyncFailureInformation> PermanentFailuresTable { get; private set; }

	internal TimeSpan NotificationPickUpDelay { get; private set; }

	internal TimeSpan TotalProcessTime => DateTime.UtcNow - firstNotificationArriveUtc;

	internal TimeSpan TotalProcessTimeForCurrentSyncCycle => DateTime.UtcNow - lastNotificationArriveUtc;

	internal TimeSpan ExecutionDelayTime => currentWorkItemScheduleUtc - lastNotificationArriveUtc + NotificationPickUpDelay;

	internal long WsCallNumber { get; private set; }

	public SyncMonitorEventTracker(SyncJob syncJob)
		: this(syncJob.CurrentWorkItem.ExternalIdentity, syncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), syncJob.CurrentWorkItem.TryCount + 1, syncJob.SyncAgentContext.SyncAgentConfig.PolicySyncSLA, syncJob.SyncAgentContext.MonitorProvider, syncJob.CurrentWorkItem.FirstChangeArriveUTC, syncJob.CurrentWorkItem.LastChangeArriveUTC, syncJob.CurrentWorkItem.ExecuteTimeUTC, syncJob.SyncAgentContext.PerfCounterProvider, syncJob.Errors, null)
	{
	}

	internal SyncMonitorEventTracker(string notificationId, string tenantId, int tryCount, TimeSpan policySyncLSA, IMonitoringNotification monitorProvider, DateTime firstNotificationArriveUtc, DateTime lastNotificationArriveUtc, DateTime currentWorkItemScheduleUtc, PerfCounterProvider perfCounterProvider, IEnumerable<SyncAgentExceptionBase> errors, Func<TimeSpan, TimeSpan> getLatencyValueDelegate)
	{
		this.notificationId = notificationId;
		this.tenantId = tenantId;
		this.tryCount = tryCount;
		this.policySyncLSA = policySyncLSA;
		this.monitorProvider = monitorProvider;
		this.firstNotificationArriveUtc = firstNotificationArriveUtc;
		this.lastNotificationArriveUtc = lastNotificationArriveUtc;
		this.currentWorkItemScheduleUtc = currentWorkItemScheduleUtc;
		this.getLatencyValueDelegate = getLatencyValueDelegate;
		ObjectSyncLatencyTable = new Dictionary<ConfigurationObjectType, PolicySyncLatencyInformation>();
		ObjectSyncStartTimeTable = new Dictionary<ConfigurationObjectType, Dictionary<LatencyType, DateTime>>();
		NonObjectSyncLatencyTable = new Dictionary<LatencyType, KeyValuePair<DateTime, TimeSpan>>
		{
			{
				LatencyType.Initialization,
				default(KeyValuePair<DateTime, TimeSpan>)
			},
			{
				LatencyType.TenantInfo,
				default(KeyValuePair<DateTime, TimeSpan>)
			},
			{
				LatencyType.PersistentQueue,
				default(KeyValuePair<DateTime, TimeSpan>)
			}
		};
		PermanentFailuresTable = new Dictionary<Guid, PolicySyncFailureInformation>();
		TransientFailuresTable = new Dictionary<Guid, PolicySyncFailureInformation>();
		this.perfCounterProvider = perfCounterProvider;
		this.errors = errors;
	}

	public void TriggerAlertIfNecessary()
	{
		foreach (PolicySyncFailureInformation value in PermanentFailuresTable.Values)
		{
			monitorProvider.PublishEvent("UnifiedPolicySync.PermanentError", tenantId, GetFailureContext(value), value.LastException);
		}
		foreach (PolicySyncFailureInformation value2 in TransientFailuresTable.Values)
		{
			if (IsSyncAuthenticationException(value2.LastException))
			{
				monitorProvider.PublishEvent("UnifiedPolicySync.PolicySyncAuthenticationError", tenantId, GetAuthenticationFailureContext(value2), value2.LastException);
			}
		}
		if (TotalProcessTime > policySyncLSA)
		{
			monitorProvider.PublishEvent("UnifiedPolicySync.PolicySyncTimeExceededError", tenantId, GetLatencyContext(), null);
		}
	}

	public void MarkNotificationPickedUp()
	{
		NotificationPickUpDelay = DateTime.UtcNow - currentWorkItemScheduleUtc;
	}

	public void TrackLatencyWrapper(LatencyType latencyType, Action action)
	{
		TrackLatencyWrapper(latencyType, ConfigurationObjectType.Policy, action);
	}

	public void TrackLatencyWrapper(LatencyType latencyType, ConfigurationObjectType objectType, Action action, bool alwaysMarkEnd = true)
	{
		int deltaObjectCount = 0;
		TrackLatencyWrapper(latencyType, objectType, ref deltaObjectCount, action, alwaysMarkEnd);
	}

	public void TrackLatencyWrapper(LatencyType latencyType, ConfigurationObjectType objectType, ref int deltaObjectCount, Action action, bool alwaysMarkEnd = true, bool markEndOnly = false)
	{
		if (!markEndOnly)
		{
			MarkSyncOperationStart(latencyType, objectType);
		}
		if (alwaysMarkEnd)
		{
			try
			{
				action();
				return;
			}
			finally
			{
				MarkSyncOperationEnd(latencyType, objectType, deltaObjectCount);
			}
		}
		try
		{
			action();
		}
		catch
		{
			MarkSyncOperationEnd(latencyType, objectType, deltaObjectCount);
			throw;
		}
	}

	public void ReportTenantLevelFailure(Exception exception, bool isPermanentError)
	{
		InternalReportFailure(exception, Guid.Empty, null, isPermanentError ? PermanentFailuresTable : TransientFailuresTable);
	}

	public void ReportObjectLevelFailure(Exception exception, ConfigurationObjectType objectType, Guid? policyId)
	{
		InternalReportFailure(exception, policyId.HasValue ? policyId.Value : Guid.Empty, objectType, PermanentFailuresTable);
	}

	public void PublishPerfData()
	{
		perfCounterProvider.IncrementBy("Total Processing Time Per Sync Request", TotalProcessTimeForCurrentSyncCycle.Ticks, "Total Processing Time Per Sync Request Base");
		perfCounterProvider.IncrementBy("Execution Delay Time Per Sync Request", ExecutionDelayTime.Ticks, "Execution Delay Time Per Sync Request Base");
		perfCounterProvider.IncrementBy("Initialization Time Per Sync Request", NonObjectSyncLatencyTable[LatencyType.Initialization].Value.Ticks, "Initialization Time Per Sync Request Base");
		ConfigurationObjectType[] array = new ConfigurationObjectType[4]
		{
			ConfigurationObjectType.Policy,
			ConfigurationObjectType.Rule,
			ConfigurationObjectType.Binding,
			ConfigurationObjectType.Association
		};
		foreach (ConfigurationObjectType key in array)
		{
			long incrementValue = 0L;
			long incrementValue2 = 0L;
			if (ObjectSyncLatencyTable.ContainsKey(key))
			{
				incrementValue = ObjectSyncLatencyTable[key].Latencies[LatencyType.FfoWsCall].Ticks;
				incrementValue2 = ObjectSyncLatencyTable[key].Latencies[LatencyType.CrudMgr].Ticks;
			}
			perfCounterProvider.IncrementBy(PerfCounters.PolicyObjectWsPerfCounters[key].Key, incrementValue, PerfCounters.PolicyObjectWsPerfCounters[key].Value);
			perfCounterProvider.IncrementBy(PerfCounters.PolicyObjectCrudMgrPerfCounters[key].Key, incrementValue2, PerfCounters.PolicyObjectCrudMgrPerfCounters[key].Value);
		}
		perfCounterProvider.IncrementBy("TenantInfo Processing Time Per Sync Request", NonObjectSyncLatencyTable[LatencyType.TenantInfo].Value.Ticks, "TenantInfo Processing Time Per Sync Request Base");
		perfCounterProvider.IncrementBy("Persistent Queue Processing Time Per Sync Request", NonObjectSyncLatencyTable[LatencyType.PersistentQueue].Value.Ticks, "Persistent Queue Processing Time Per Sync Request Base");
		perfCounterProvider.Increment("Processed Sync Request Number Per Second");
		perfCounterProvider.Increment("Processed Sync Request Number");
		if (!errors.Any())
		{
			perfCounterProvider.Increment("Successful Sync Request Number Per Second");
			perfCounterProvider.Increment("Successful Sync Request Number");
		}
		else
		{
			int num = errors.Count((SyncAgentExceptionBase p) => p is SyncAgentTransientException && !(p is PolicyConfigProviderTransientException));
			if (num > 0)
			{
				perfCounterProvider.IncrementBy("Policy Sync Ws Call Transient Error Number Per Second", num);
				perfCounterProvider.IncrementBy("Policy Sync Ws Call Transient Error Number", num);
			}
			int num2 = errors.Count((SyncAgentExceptionBase p) => p is PolicyConfigProviderTransientException);
			if (num2 > 0)
			{
				perfCounterProvider.IncrementBy("Policy Sync CrudMgr Transient Error Number Per Second", num2);
				perfCounterProvider.IncrementBy("Policy Sync CrudMgr Transient Error Number", num2);
			}
			int num3 = errors.Count((SyncAgentExceptionBase p) => p is SyncAgentPermanentException && !(p.InnerException is GrayException) && !(p is PolicyConfigProviderPermanentException));
			if (num3 > 0)
			{
				perfCounterProvider.IncrementBy("Policy Sync Ws Call Permanent Error Number Per Second", num3);
				perfCounterProvider.IncrementBy("Policy Sync Ws Call Permanent Error Number", num3);
			}
			int num4 = errors.Count((SyncAgentExceptionBase p) => p is PolicyConfigProviderPermanentException);
			if (num4 > 0)
			{
				perfCounterProvider.IncrementBy("Policy Sync CrudMgr Permanent Error Number Per Second", num4);
				perfCounterProvider.IncrementBy("Policy Sync CrudMgr Permanent Error Number", num4);
			}
		}
		if (tryCount > 1)
		{
			perfCounterProvider.Increment("Sync Request Retry Number Per Second");
			perfCounterProvider.Increment("Sync Request Retry Number");
		}
		perfCounterProvider.IncrementBy("Ws Call Number Per Sync Request", WsCallNumber, "Ws Call Number Per Sync Request Base");
		perfCounterProvider.Increment("Tenant Number Per Sync Request", "Tenant Number Per Sync Request Base");
		long incrementValue3 = ObjectSyncLatencyTable.Values.Sum((PolicySyncLatencyInformation p) => p.Count);
		perfCounterProvider.IncrementBy("Object Number Per Sync Request", incrementValue3, "Object Number Per Sync Request Base");
	}

	internal static bool IsSyncAuthenticationException(Exception exception)
	{
		if (exception is SyncAgentExceptionBase && exception.InnerException is WebException)
		{
			WebException ex = (WebException)exception.InnerException;
			if (ex.Response is HttpWebResponse { StatusCode: var statusCode } && (statusCode == HttpStatusCode.Forbidden || statusCode == HttpStatusCode.Unauthorized))
			{
				return true;
			}
		}
		return false;
	}

	private void InitializeForType(ConfigurationObjectType objectType)
	{
		if (!ObjectSyncStartTimeTable.ContainsKey(objectType))
		{
			ObjectSyncStartTimeTable[objectType] = new Dictionary<LatencyType, DateTime>();
			ObjectSyncLatencyTable[objectType] = new PolicySyncLatencyInformation(objectType, 0, getLatencyValueDelegate);
			ObjectSyncLatencyTable[objectType].Latencies[LatencyType.FfoWsCall] = TimeSpan.Zero;
			ObjectSyncLatencyTable[objectType].Latencies[LatencyType.CrudMgr] = TimeSpan.Zero;
		}
	}

	private void MarkSyncOperationStart(LatencyType latencyType, ConfigurationObjectType objectType)
	{
		DateTime utcNow = DateTime.UtcNow;
		switch (latencyType)
		{
		case LatencyType.Initialization:
		case LatencyType.TenantInfo:
		case LatencyType.PersistentQueue:
			NonObjectSyncLatencyTable[latencyType] = new KeyValuePair<DateTime, TimeSpan>(utcNow, NonObjectSyncLatencyTable[latencyType].Value);
			break;
		case LatencyType.FfoWsCall:
		case LatencyType.CrudMgr:
			InitializeForType(objectType);
			ObjectSyncStartTimeTable[objectType][latencyType] = utcNow;
			if (latencyType == LatencyType.FfoWsCall)
			{
				WsCallNumber++;
			}
			break;
		default:
			throw new NotSupportedException();
		}
	}

	private void MarkSyncOperationEnd(LatencyType latencyType, ConfigurationObjectType objectType, int deltaObjectCount = 0)
	{
		DateTime utcNow = DateTime.UtcNow;
		switch (latencyType)
		{
		case LatencyType.Initialization:
		case LatencyType.TenantInfo:
		case LatencyType.PersistentQueue:
		{
			TimeSpan value = NonObjectSyncLatencyTable[latencyType].Value + GetLatencyValue(utcNow - NonObjectSyncLatencyTable[latencyType].Key);
			NonObjectSyncLatencyTable[latencyType] = new KeyValuePair<DateTime, TimeSpan>(NonObjectSyncLatencyTable[latencyType].Key, value);
			break;
		}
		case LatencyType.FfoWsCall:
		case LatencyType.CrudMgr:
			ObjectSyncLatencyTable[objectType].Count += deltaObjectCount;
			ObjectSyncLatencyTable[objectType].Latencies[latencyType] += GetLatencyValue(utcNow - ObjectSyncStartTimeTable[objectType][latencyType]);
			break;
		default:
			throw new NotSupportedException();
		}
	}

	private string GetLatencyContext()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PolicySyncLatencyInformation value in ObjectSyncLatencyTable.Values)
		{
			stringBuilder.Append(value.ToString());
		}
		return $"NotificationId={notificationId};Timestamp={DateTime.UtcNow}\r\nLatencies:\r\nTotalProcessTime={(int)TotalProcessTime.TotalSeconds},TryCount={tryCount}\r\nCurrentCycle:NotifyPickUpDelay={(int)NotificationPickUpDelay.TotalSeconds};Initialization={(int)NonObjectSyncLatencyTable[LatencyType.Initialization].Value.TotalSeconds};{stringBuilder.ToString()}";
	}

	private string GetAuthenticationFailureContext(PolicySyncFailureInformation info)
	{
		return $"NotificationId={notificationId}\r\nTimestamp={DateTime.UtcNow}\r\n{info.ToString()}";
	}

	private string GetFailureContext(PolicySyncFailureInformation info)
	{
		return $"NotificationId={notificationId}\r\nTimestamp={DateTime.UtcNow}\r\n{info.ToString()}";
	}

	private void InternalReportFailure(Exception exception, Guid policyId, ConfigurationObjectType? objectType, Dictionary<Guid, PolicySyncFailureInformation> failuresTable)
	{
		if (!failuresTable.ContainsKey(policyId))
		{
			failuresTable[policyId] = new PolicySyncFailureInformation(policyId);
		}
		if (objectType.HasValue)
		{
			failuresTable[policyId].ObjectTypes.Add(objectType.Value);
		}
		failuresTable[policyId].LastException = exception;
	}

	private TimeSpan GetLatencyValue(TimeSpan latency)
	{
		if (getLatencyValueDelegate == null)
		{
			return latency;
		}
		return getLatencyValueDelegate(latency);
	}
}
