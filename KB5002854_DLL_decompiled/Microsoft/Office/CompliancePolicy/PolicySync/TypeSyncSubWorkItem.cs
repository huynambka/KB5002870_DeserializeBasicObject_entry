using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal sealed class TypeSyncSubWorkItem : SubWorkItemBase
{
	private PolicyVersion latestVersion;

	public TypeSyncSubWorkItem(SyncJob syncJob, SyncChangeInfo changeInfo)
		: base(syncJob, changeInfo)
	{
	}

	public override void Execute()
	{
		base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync TypeSync SubWorkItem Begin", $"Unified Policy Sync TypeSync SubWorkItem Begin for {base.ChangeInfo.ObjectType}", null);
		if (!Initialize())
		{
			return;
		}
		bool firstQuery = true;
		bool flag = true;
		while (!base.SyncJob.HostStateProvider.IsShuttingDown() && flag)
		{
			PolicyChange singleTenantChanges = base.SyncJob.SyncSvcClient.GetSingleTenantChanges(BuildTenantCookie(firstQuery), base.SyncJob.MonitorEventTracker);
			LogDeltaObjectCollectionFromMasterStore(singleTenantChanges);
			if (singleTenantChanges == null || singleTenantChanges.Changes == null || !singleTenantChanges.Changes.Any())
			{
				flag = false;
				continue;
			}
			flag = CommitChanges(singleTenantChanges);
			firstQuery = false;
		}
		if (!base.SyncJob.HostStateProvider.IsShuttingDown())
		{
			OnNoMorePage();
		}
		base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync TypeSync SubWorkItem End", $"Unified Policy Sync TypeSync SubWorkItem End for {base.ChangeInfo.ObjectType}", null);
	}

	public override void BeginExecute(Action<SubWorkItemBase> callback)
	{
		base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync TypeSync SubWorkItem Begin", $"Unified Policy Sync TypeSync SubWorkItem Begin for {base.ChangeInfo.ObjectType}", null);
		base.ExternalCallback = callback;
		if (Initialize())
		{
			base.SyncJob.SyncSvcClient.BeginGetSingleTenantChanges(BuildTenantCookie(firstQuery: true), InternalCallback, null, base.SyncJob.MonitorEventTracker);
		}
		else
		{
			base.ExternalCallback(this);
		}
	}

	protected override void InternalCallback(IAsyncResult ar)
	{
		try
		{
			PolicyChange policyChange = base.SyncJob.SyncSvcClient.EndGetSingleTenantChanges(ar, base.SyncJob.MonitorEventTracker, base.ChangeInfo.ObjectType);
			LogDeltaObjectCollectionFromMasterStore(policyChange);
			bool flag = false;
			flag = policyChange != null && policyChange.Changes != null && policyChange.Changes.Any() && CommitChanges(policyChange);
			if (!base.SyncJob.HostStateProvider.IsShuttingDown() && flag)
			{
				base.SyncJob.SyncSvcClient.BeginGetSingleTenantChanges(BuildTenantCookie(firstQuery: false), InternalCallback, null, base.SyncJob.MonitorEventTracker);
				return;
			}
			if (!base.SyncJob.HostStateProvider.IsShuttingDown())
			{
				OnNoMorePage();
			}
		}
		catch (Exception lastError)
		{
			base.LastError = lastError;
		}
		base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync TypeSync SubWorkItem End", $"Unified Policy Sync TypeSync SubWorkItem End for {base.ChangeInfo.ObjectType}", null);
		base.ExternalCallback(this);
	}

	private bool Initialize()
	{
		bool result = true;
		latestVersion = base.SyncJob.TenantInfo.SyncInfoTable[base.ChangeInfo.ObjectType].LatestVersion;
		if (base.IsFullSync)
		{
			base.LocalObjectList = LoadLocalObjectList();
		}
		else
		{
			PolicyVersion version = base.ChangeInfo.Version;
			if (null != latestVersion && null != version && latestVersion.CompareTo(version) >= 0)
			{
				result = false;
				base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync TypeSync SubWorkItem Skipped", $"Unified Policy Sync TypeSync SubWorkItem Skipped for {base.ChangeInfo.ObjectType} because the workload version is equal or higher than the master version", null);
			}
		}
		return result;
	}

	private bool CommitChanges(PolicyChange policyChanges)
	{
		IEnumerable<PolicyConfigurationBase> enumerable = policyChanges.Changes.OrderBy((PolicyConfigurationBase p) => p.Version);
		TenantCookie newCookie = policyChanges.NewCookie;
		foreach (PolicyConfigurationBase deltaObject in enumerable)
		{
			if (!ShouldProcessDelta(deltaObject))
			{
				continue;
			}
			CommitObjectWrapper(delegate
			{
				ProcessDelta(deltaObject, deltaObject.ObjectId, base.ChangeInfo);
				if (null == latestVersion || (null != latestVersion && null != deltaObject.Version && deltaObject.Version.CompareTo(latestVersion) > 0))
				{
					latestVersion = deltaObject.Version;
				}
			}, SubWorkItemBase.CreateErrorStatus(deltaObject.ObjectType, deltaObject.ObjectId, SubWorkItemBase.GetParentObjectId(deltaObject), (deltaObject == null) ? null : deltaObject.Version, SubWorkItemBase.GetObjectMode(deltaObject)));
		}
		TenantInfo tenantInfo = base.SyncJob.TenantInfo;
		SyncInfo syncInfo = tenantInfo.SyncInfoTable[base.ChangeInfo.ObjectType];
		syncInfo.PreviousSyncCookie = syncInfo.CurrentSyncCookie;
		syncInfo.CurrentSyncCookie = newCookie.Cookie;
		syncInfo.LatestVersion = latestVersion;
		if (policyChanges.LastKnownGoodEndpointUri != null)
		{
			tenantInfo.SyncSvcUrl = policyChanges.LastKnownGoodEndpointUri.ToString();
		}
		base.SyncJob.MonitorEventTracker.TrackLatencyWrapper(LatencyType.TenantInfo, delegate
		{
			base.SyncJob.TenantInfoProvider.Save(tenantInfo);
		});
		base.SyncJob.MonitoringStatusCache.PublishStatus();
		return true;
	}

	private void OnNoMorePage()
	{
		if (base.IsFullSync)
		{
			DeleteLocalDangleObjects();
			base.SyncJob.MonitoringStatusCache.PublishStatus();
			return;
		}
		PolicyVersion version = base.ChangeInfo.Version;
		if (!(null != latestVersion) || !(null != version) || latestVersion.CompareTo(version) >= 0)
		{
			return;
		}
		SyncAgentTransientException ex = new SyncAgentTransientException("Due to ffo DB replica delay, the latest change can not be retrieved. To be retried in the next sync cycle", isPerObjectException: false);
		throw ex;
	}

	private void DeleteLocalDangleObjects()
	{
		IEnumerable<PolicyConfigBase> enumerable = base.LocalObjectList.Select((KeyValuePair<Guid, PolicyConfigBase> keyValPair) => keyValPair.Value);
		HashSet<PolicyConfigBase> deletedObjectList = new HashSet<PolicyConfigBase>();
		foreach (PolicyConfigBase dangleObj in enumerable)
		{
			Action commitObjectDelegate = delegate
			{
				base.SyncJob.PolicyConfigProvider.DeleteWrapper(dangleObj, delegate(PolicyConfigBase obj)
				{
					deletedObjectList.Add(obj);
				}, base.SyncJob.MonitorEventTracker);
			};
			CommitObjectWrapper(commitObjectDelegate, SubWorkItemBase.CreateErrorStatus(base.ChangeInfo.ObjectType, dangleObj.Identity, SubWorkItemBase.GetParentObjectId(dangleObj), (dangleObj == null) ? null : dangleObj.Version, SubWorkItemBase.GetObjectMode(dangleObj)));
		}
		foreach (PolicyConfigBase item in deletedObjectList)
		{
			OnObjectDeleted(item);
		}
	}

	private Dictionary<Guid, PolicyConfigBase> LoadLocalObjectList()
	{
		Dictionary<Guid, PolicyConfigBase> result = new Dictionary<Guid, PolicyConfigBase>();
		IEnumerable<PolicyConfigBase> enumerable = null;
		ConfigurationObjectType objectType = base.ChangeInfo.ObjectType;
		switch (objectType)
		{
		case ConfigurationObjectType.Association:
			enumerable = GetAllWrapper(objectType);
			break;
		case ConfigurationObjectType.Policy:
			enumerable = LoadLocalPolicies();
			break;
		case ConfigurationObjectType.Rule:
		case ConfigurationObjectType.Binding:
			if (base.SyncJob.LocalPolicyIdList == null)
			{
				LoadLocalPolicies();
			}
			if (base.SyncJob.LocalPolicyIdList.Any())
			{
				enumerable = GetAllWrapper(objectType, base.SyncJob.LocalPolicyIdList);
			}
			break;
		}
		if (enumerable != null && enumerable.Any())
		{
			result = enumerable.ToDictionary((PolicyConfigBase p) => p.Identity);
		}
		return result;
	}

	private IEnumerable<PolicyConfigBase> LoadLocalPolicies()
	{
		bool flag = base.SyncJob.CurrentWorkItem.WorkItemInfo.ContainsKey(ConfigurationObjectType.Binding) || base.SyncJob.CurrentWorkItem.WorkItemInfo.ContainsKey(ConfigurationObjectType.Rule);
		bool flag2 = base.SyncJob.LocalPolicyIdList == null && flag;
		if (flag2)
		{
			base.SyncJob.LocalPolicyIdList = new List<Guid>(0);
		}
		IEnumerable<PolicyConfigBase> allWrapper = GetAllWrapper(ConfigurationObjectType.Policy);
		if (allWrapper != null && allWrapper.Any() && flag2)
		{
			base.SyncJob.LocalPolicyIdList = allWrapper.Select((PolicyConfigBase p) => p.Identity).ToList();
		}
		return allWrapper;
	}

	private TenantCookie BuildTenantCookie(bool firstQuery)
	{
		return new TenantCookie(base.SyncJob.CurrentWorkItem.TenantContext.TenantId, (base.IsFullSync && firstQuery) ? null : base.SyncJob.TenantInfo.SyncInfoTable[base.ChangeInfo.ObjectType].CurrentSyncCookie, base.SyncJob.CurrentWorkItem.Workload, base.ChangeInfo.ObjectType, base.IsFullSync ? new DateTime?(DateTime.UtcNow) : ((DateTime?)null));
	}
}
