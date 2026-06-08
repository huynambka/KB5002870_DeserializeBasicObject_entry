using System;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal sealed class ObjectSyncSubWorkItem : SubWorkItemBase
{
	public ObjectSyncSubWorkItem(SyncJob syncJob, SyncChangeInfo changeInfo)
		: base(syncJob, changeInfo)
	{
	}

	public override void Execute()
	{
		base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync ObjectSync SubWorkItem Begin", $"Unified Policy Sync ObjectSync SubWorkItem Begin for {base.ChangeInfo.ObjectType} object {base.ChangeInfo.ObjectId.Value}", null);
		Guid objectId = base.ChangeInfo.ObjectId.Value;
		Guid tenantId = base.SyncJob.CurrentWorkItem.TenantContext.TenantId;
		PolicyConfigurationBase deltaObject = base.SyncJob.SyncSvcClient.GetObject(SyncCallerContext.Create(base.SyncJob.SyncAgentContext.SyncAgentConfig.PartnerName), tenantId, base.ChangeInfo.ObjectType, objectId, includeDeletedObjects: true, base.SyncJob.MonitorEventTracker);
		LogDeltaObjectFromMasterStore(deltaObject);
		if (ShouldProcessDelta(deltaObject))
		{
			CommitObjectWrapper(delegate
			{
				ProcessDelta(deltaObject, objectId, base.ChangeInfo);
			}, SubWorkItemBase.CreateErrorStatus(base.ChangeInfo.ObjectType, objectId, SubWorkItemBase.GetParentObjectId(deltaObject), (deltaObject == null) ? null : deltaObject.Version, SubWorkItemBase.GetObjectMode(deltaObject)));
		}
		base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync ObjectSync SubWorkItem End", $"Unified Policy Sync ObjectSync SubWorkItem End for {base.ChangeInfo.ObjectType} object {base.ChangeInfo.ObjectId.Value}", null);
	}

	public override void BeginExecute(Action<SubWorkItemBase> callback)
	{
		base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync ObjectSync SubWorkItem Begin", $"Unified Policy Sync ObjectSync SubWorkItem Begin for {base.ChangeInfo.ObjectType} object {base.ChangeInfo.ObjectId.Value}", null);
		base.ExternalCallback = callback;
		Guid value = base.ChangeInfo.ObjectId.Value;
		Guid tenantId = base.SyncJob.CurrentWorkItem.TenantContext.TenantId;
		base.SyncJob.SyncSvcClient.BeginGetObject(SyncCallerContext.Create(base.SyncJob.SyncAgentContext.SyncAgentConfig.PartnerName), tenantId, base.ChangeInfo.ObjectType, value, includeDeletedObjects: true, InternalCallback, null, base.SyncJob.MonitorEventTracker);
	}

	protected override void InternalCallback(IAsyncResult ar)
	{
		try
		{
			PolicyConfigurationBase deltaObject = base.SyncJob.SyncSvcClient.EndGetObject(ar, base.SyncJob.MonitorEventTracker, base.ChangeInfo.ObjectType);
			LogDeltaObjectFromMasterStore(deltaObject);
			if (ShouldProcessDelta(deltaObject))
			{
				CommitObjectWrapper(delegate
				{
					ProcessDelta(deltaObject, base.ChangeInfo.ObjectId.Value, base.ChangeInfo);
				}, SubWorkItemBase.CreateErrorStatus(base.ChangeInfo.ObjectType, base.ChangeInfo.ObjectId.Value, SubWorkItemBase.GetParentObjectId(deltaObject), (deltaObject == null) ? null : deltaObject.Version, SubWorkItemBase.GetObjectMode(deltaObject)));
			}
		}
		catch (Exception lastError)
		{
			base.LastError = lastError;
		}
		base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync ObjectSync SubWorkItem End", $"Unified Policy Sync ObjectSync SubWorkItem End for {base.ChangeInfo.ObjectType} object {base.ChangeInfo.ObjectId.Value}", null);
		base.ExternalCallback(this);
	}
}
