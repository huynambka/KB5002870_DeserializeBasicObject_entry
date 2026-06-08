using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal sealed class SyncJob : JobBase
{
	private static readonly TimeSpan DefaultPendingWorkItemExpirationTimeSpan = TimeSpan.FromMinutes(30.0);

	private static readonly ConcurrentDictionary<Guid, DateTime> PendingWorkItemDict = new ConcurrentDictionary<Guid, DateTime>();

	private readonly bool noCleanUp;

	private Queue<SubWorkItemBase> subWorkItemQueue;

	private Dictionary<ConfigurationObjectType, List<SyncChangeInfo>> nextSyncCycleWork;

	internal SyncWorkItem CurrentWorkItem { get; set; }

	internal List<SyncAgentExceptionBase> Errors { get; set; }

	internal HashSet<Guid> DeletedObjectList { get; set; }

	internal IPolicySyncWebserviceClient SyncSvcClient { get; set; }

	internal ITenantInfoProvider TenantInfoProvider { get; set; }

	internal PolicyConfigProvider PolicyConfigProvider { get; set; }

	internal TenantInfo TenantInfo { get; set; }

	internal List<Guid> LocalPolicyIdList { get; set; }

	internal DiagnosticsMonitoringStatusCache MonitoringStatusCache { get; set; }

	internal bool IsLastTry => !base.SyncAgentContext.SyncAgentConfig.RetryStrategy.CanRetry(CurrentWorkItem.TryCount);

	internal SyncMonitorEventTracker MonitorEventTracker { get; set; }

	private bool HasTenantLevelErrors
	{
		get
		{
			if (Errors.Any())
			{
				SyncAgentExceptionBase syncAgentExceptionBase = Errors.Last();
				return !syncAgentExceptionBase.IsPerObjectException;
			}
			return false;
		}
	}

	private bool HasTenantLevelPermanentErrors
	{
		get
		{
			if (Errors.Any())
			{
				SyncAgentExceptionBase syncAgentExceptionBase = Errors.Last();
				if (!syncAgentExceptionBase.IsPerObjectException)
				{
					if (!(syncAgentExceptionBase is SyncAgentPermanentException))
					{
						return IsLastTry;
					}
					return true;
				}
				return false;
			}
			return false;
		}
	}

	private bool AreAllErrorsObjectPermanentErrors
	{
		get
		{
			if (Errors.Any())
			{
				foreach (SyncAgentExceptionBase error in Errors)
				{
					if (!error.IsPerObjectException || error is SyncAgentTransientException)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
	}

	public SyncJob(IEnumerable<WorkItemBase> workItems, Action<JobBase> onJobCompleted, SyncAgentContext syncAgentContext)
		: base(workItems, onJobCompleted, syncAgentContext)
	{
		if (base.WorkItems.Count() != 1)
		{
			throw new ArgumentException("For sync job, only one work item per job is allowed. The input work item count is instead " + base.WorkItems.Count());
		}
		nextSyncCycleWork = new Dictionary<ConfigurationObjectType, List<SyncChangeInfo>>();
		CurrentWorkItem = (SyncWorkItem)base.WorkItems.First();
		Errors = new List<SyncAgentExceptionBase>(0);
		DeletedObjectList = new HashSet<Guid>();
		MonitorEventTracker = new SyncMonitorEventTracker(this);
	}

	internal SyncJob(IEnumerable<WorkItemBase> workItems, Action<JobBase> onJobCompleted, SyncAgentContext syncAgentContext, bool noCleanUp = false)
		: this(workItems, onJobCompleted, syncAgentContext)
	{
		this.noCleanUp = noCleanUp;
	}

	public override void Begin(object state)
	{
		base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", CurrentWorkItem.TenantContext.TenantId.ToString(), CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync Job Begin", "Unified Policy Sync Job Begin. " + Utility.GetThreadPoolStatus(), null);
		MonitorEventTracker.MarkNotificationPickedUp();
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime;
		PendingWorkItemDict.Where((KeyValuePair<Guid, DateTime> pendingWorkItem) => utcNow > pendingWorkItem.Value).ToList().ForEach(delegate(KeyValuePair<Guid, DateTime> expriedPendingWorkItem)
		{
			PendingWorkItemDict.TryRemove(expriedPendingWorkItem.Key, out dateTime);
		});
		if (PendingWorkItemDict.ContainsKey(CurrentWorkItem.GetPrimaryKey()) || !PendingWorkItemDict.TryAdd(CurrentWorkItem.GetPrimaryKey(), utcNow + DefaultPendingWorkItemExpirationTimeSpan))
		{
			base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", CurrentWorkItem.TenantContext.TenantId.ToString(), CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync Job Throttling", "Unified Policy Sync Job Throttling due to concurrency.", null);
			try
			{
				GrayException.MapAndReportGrayExceptions(delegate
				{
					MonitorEventTracker.TrackLatencyWrapper(LatencyType.PersistentQueue, delegate
					{
						base.OnJobCompleted(this);
					});
				});
				return;
			}
			catch (GrayException)
			{
				return;
			}
		}
		subWorkItemQueue = BuildSubWorkitemQueue(CurrentWorkItem);
		if (base.SyncAgentContext.SyncAgentConfig.AsyncCallSyncSvc)
		{
			SubWorkItemBase subWorkItem = subWorkItemQueue.Dequeue();
			if (ExecuteSubWorkItemWrapper(delegate
			{
				subWorkItem.BeginExecute(OnSubWorkItemEnd);
			}, subWorkItem, isAsyncBegin: true))
			{
				OnWorkItemCompleted(CurrentWorkItem);
			}
			return;
		}
		bool flag = false;
		while (!flag)
		{
			SubWorkItemBase subWorkItem2 = subWorkItemQueue.Dequeue();
			flag = ExecuteSubWorkItemWrapper(delegate
			{
				subWorkItem2.Execute();
			}, subWorkItem2);
		}
		OnWorkItemCompleted(CurrentWorkItem);
	}

	internal void OnPolicyConfigReturnedFromMasterStore(PolicyConfigurationBase deltaObject)
	{
		MonitoringStatusCache.UpdateCache(deltaObject.ObjectId, deltaObject.ObjectType, deltaObject.Version, deltaObject.Workload, UnifiedPolicyMonitoringStage.Syncing, "Started");
	}

	internal void OnPolicyConfigCommitted(PolicyConfigBase policyConfigObject)
	{
		MonitoringStatusCache.UpdateCache(policyConfigObject.Identity, policyConfigObject.ObjectType, policyConfigObject.Version, policyConfigObject.Workload, UnifiedPolicyMonitoringStage.Synced, "Success");
	}

	internal void OnPolicyApplicationChangeScheduled(PolicyConfigBase policyConfigObject)
	{
		MonitoringStatusCache.UpdateCache(policyConfigObject.Identity, policyConfigObject.ObjectType, policyConfigObject.Version, policyConfigObject.Workload, UnifiedPolicyMonitoringStage.Applying, "Scheduled");
	}

	internal void OnPolicyConfigCommitError(UnifiedPolicyStatus statusToPublish, Exception ex)
	{
		MonitoringStatusCache.UpdateCache(statusToPublish.ObjectId, statusToPublish.ObjectType, statusToPublish.Version, statusToPublish.Workload, UnifiedPolicyMonitoringStage.Syncing, "Error", ex.ToString());
	}

	internal void OnPolicyConfigDropped(PolicyConfigurationBase deltaObject)
	{
		if (deltaObject is BindingConfiguration)
		{
			BindingConfiguration bindingConfiguration = (BindingConfiguration)deltaObject;
			if (bindingConfiguration.AppliedScopes != null && bindingConfiguration.AppliedScopes.Changed && bindingConfiguration.AppliedScopes.RemovedValues != null)
			{
				foreach (ScopeConfiguration removedValue in bindingConfiguration.AppliedScopes.RemovedValues)
				{
					MonitoringStatusCache.DropCache(removedValue.ObjectId);
				}
			}
		}
		MonitoringStatusCache.DropCache(deltaObject.ObjectId);
	}

	private Queue<SubWorkItemBase> BuildSubWorkitemQueue(SyncWorkItem workItem)
	{
		Queue<SubWorkItemBase> queue = new Queue<SubWorkItemBase>();
		queue.Enqueue(new InitializationSubWorkItem(this));
		ConfigurationObjectType[] array = new ConfigurationObjectType[5]
		{
			ConfigurationObjectType.Policy,
			ConfigurationObjectType.Rule,
			ConfigurationObjectType.Binding,
			ConfigurationObjectType.Association,
			ConfigurationObjectType.Scope
		};
		foreach (ConfigurationObjectType key in array)
		{
			if (!workItem.WorkItemInfo.ContainsKey(key))
			{
				continue;
			}
			foreach (SyncChangeInfo item in workItem.WorkItemInfo[key])
			{
				queue.Enqueue(item.ObjectId.HasValue ? ((SubWorkItemBase)new ObjectSyncSubWorkItem(this, item)) : ((SubWorkItemBase)new TypeSyncSubWorkItem(this, item)));
			}
		}
		return queue;
	}

	private void OnSubWorkItemEnd(SubWorkItemBase subWorkItem)
	{
		if (ExecuteSubWorkItemWrapper(delegate
		{
			subWorkItem.EndExecute();
		}, subWorkItem))
		{
			OnWorkItemCompleted(CurrentWorkItem);
			return;
		}
		SubWorkItemBase nextSubWorkItem = subWorkItemQueue.Dequeue();
		if (ExecuteSubWorkItemWrapper(delegate
		{
			nextSubWorkItem.BeginExecute(OnSubWorkItemEnd);
		}, nextSubWorkItem, isAsyncBegin: true))
		{
			OnWorkItemCompleted(CurrentWorkItem);
		}
	}

	private bool ExecuteSubWorkItemWrapper(Action executeDelegate, SubWorkItemBase subWorkItem, bool isAsyncBegin = false)
	{
		bool stopEntireWorkItem = false;
		bool currentSubWorkItemSuccess = false;
		try
		{
			GrayException.MapAndReportGrayExceptions(delegate
			{
				try
				{
					executeDelegate();
					currentSubWorkItemSuccess = true;
				}
				catch (SyncAgentTransientException ex2)
				{
					Errors.Add(ex2);
					if (!IsLastTry)
					{
						AddToNextSyncCycle(subWorkItem);
					}
					if (!ex2.IsPerObjectException)
					{
						stopEntireWorkItem = true;
					}
				}
				catch (SyncAgentPermanentException ex3)
				{
					Errors.Add(ex3);
					stopEntireWorkItem = !ex3.IsPerObjectException;
				}
			});
		}
		catch (GrayException ex)
		{
			SyncAgentPermanentException item = new SyncAgentPermanentException(ex.Message, ex, isPerObjectException: false);
			Errors.Add(item);
			stopEntireWorkItem = true;
		}
		if (!stopEntireWorkItem)
		{
			if ((!currentSubWorkItemSuccess && subWorkItem is InitializationSubWorkItem) || base.HostStateProvider.IsShuttingDown())
			{
				stopEntireWorkItem = true;
			}
			if (!stopEntireWorkItem)
			{
				if (!isAsyncBegin)
				{
					stopEntireWorkItem = !subWorkItemQueue.Any();
				}
				else if (!currentSubWorkItemSuccess)
				{
					if (subWorkItemQueue.Any())
					{
						SubWorkItemBase nextSubWorkItem = subWorkItemQueue.Dequeue();
						ThreadPool.QueueUserWorkItem(delegate
						{
							if (ExecuteSubWorkItemWrapper(delegate
							{
								nextSubWorkItem.BeginExecute(OnSubWorkItemEnd);
							}, nextSubWorkItem, isAsyncBegin: true))
							{
								OnWorkItemCompleted(CurrentWorkItem);
							}
						});
					}
					else
					{
						stopEntireWorkItem = true;
					}
				}
			}
		}
		return stopEntireWorkItem;
	}

	private void OnWorkItemCompleted(SyncWorkItem workItem)
	{
		try
		{
			GrayException.MapAndReportGrayExceptions(delegate
			{
				try
				{
					if (Errors.Any())
					{
						workItem.Status = WorkItemStatus.Fail;
						foreach (SyncAgentExceptionBase error in Errors)
						{
							base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", CurrentWorkItem.TenantContext.TenantId.ToString(), CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Error, "Unified Policy Sync Job Error", "Unified Policy Sync Job Error", error);
						}
					}
					else
					{
						workItem.Status = (nextSyncCycleWork.Any() ? WorkItemStatus.Stopped : WorkItemStatus.Success);
					}
					workItem.Errors = Errors;
					int tryCount = workItem.TryCount;
					if (HasTenantLevelPermanentErrors || AreAllErrorsObjectPermanentErrors)
					{
						workItem.TryCount = -1;
					}
					else
					{
						while (subWorkItemQueue.Any())
						{
							AddToNextSyncCycle(subWorkItemQueue.Dequeue());
						}
					}
					if (nextSyncCycleWork.Any())
					{
						workItem.WorkItemInfo = nextSyncCycleWork;
					}
					if (HasTenantLevelErrors)
					{
						MonitorEventTracker.ReportTenantLevelFailure(Errors.Last(), HasTenantLevelPermanentErrors);
					}
					if (MonitoringStatusCache != null)
					{
						MonitoringStatusCache.PublishStatus(Errors.LastOrDefault((SyncAgentExceptionBase e) => !e.IsPerObjectException));
					}
					if (TenantInfo != null)
					{
						DateTime utcNow = DateTime.UtcNow;
						switch (workItem.Status)
						{
						case WorkItemStatus.Success:
							TenantInfo.LastSuccessfulSyncUTC = utcNow;
							break;
						case WorkItemStatus.Fail:
							TenantInfo.LastErrorTimeUTC = utcNow;
							TenantInfo.LastErrors = workItem.Errors.Select((SyncAgentExceptionBase p) => new SerializableException(p).ExceptionChain).ToArray();
							break;
						case WorkItemStatus.Stopped:
							if (workItem.Errors.Any())
							{
								TenantInfo.LastErrorTimeUTC = utcNow;
								TenantInfo.LastErrors = workItem.Errors.Select((SyncAgentExceptionBase p) => new SerializableException(p).ExceptionChain).ToArray();
							}
							break;
						}
						TenantInfo.LastAttemptedSyncUTC = utcNow;
						MonitorEventTracker.TrackLatencyWrapper(LatencyType.TenantInfo, delegate
						{
							TenantInfoProvider.Save(TenantInfo);
						});
					}
					if (!noCleanUp)
					{
						if (SyncSvcClient != null)
						{
							SyncSvcClient.Dispose();
							SyncSvcClient = null;
						}
						if (PolicyConfigProvider != null)
						{
							PolicyConfigProvider.Dispose();
							PolicyConfigProvider = null;
						}
						if (TenantInfoProvider != null)
						{
							TenantInfoProvider.Dispose();
							TenantInfoProvider = null;
						}
					}
					if (base.SyncAgentContext.SyncAgentConfig.EnableMonitor)
					{
						MonitorEventTracker.TriggerAlertIfNecessary();
					}
					base.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", CurrentWorkItem.TenantContext.TenantId.ToString(), CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync Job End", string.Format($"Unified Policy Sync Job End. Result is {workItem.Status}. TryCount is {tryCount}."), null);
					MonitorEventTracker.TrackLatencyWrapper(LatencyType.PersistentQueue, delegate
					{
						base.OnJobCompleted(this);
					});
					PendingWorkItemDict.TryRemove(workItem.GetPrimaryKey(), out var _);
					MonitorEventTracker.PublishPerfData();
				}
				catch (SyncAgentExceptionBase)
				{
				}
			});
		}
		catch (GrayException)
		{
		}
	}

	private void AddToNextSyncCycle(SubWorkItemBase subWorkItem)
	{
		if (subWorkItem is ObjectSyncSubWorkItem || subWorkItem is TypeSyncSubWorkItem)
		{
			ConfigurationObjectType objectType = subWorkItem.ChangeInfo.ObjectType;
			if (!nextSyncCycleWork.ContainsKey(objectType))
			{
				nextSyncCycleWork[objectType] = new List<SyncChangeInfo>(4);
			}
			nextSyncCycleWork[objectType].Add(subWorkItem.ChangeInfo);
		}
	}
}
