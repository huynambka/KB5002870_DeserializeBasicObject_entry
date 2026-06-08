using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal abstract class SubWorkItemBase
{
	public SyncChangeInfo ChangeInfo { get; private set; }

	protected bool IsFullSync { get; private set; }

	protected Dictionary<Guid, PolicyConfigBase> LocalObjectList { get; set; }

	protected SyncJob SyncJob { get; private set; }

	protected Exception LastError { get; set; }

	protected Action<SubWorkItemBase> ExternalCallback { get; set; }

	public SubWorkItemBase(SyncJob syncJob, SyncChangeInfo changeInfo = null)
	{
		ArgumentValidator.ThrowIfNull("syncJob", syncJob);
		SyncJob = syncJob;
		IsFullSync = SyncJob.CurrentWorkItem.FullSyncForTenant;
		ChangeInfo = changeInfo;
	}

	public abstract void Execute();

	public abstract void BeginExecute(Action<SubWorkItemBase> callback);

	public void EndExecute()
	{
		if (LastError != null)
		{
			throw LastError;
		}
	}

	internal static Guid? GetParentObjectId(PolicyConfigBase localObject)
	{
		if (localObject == null || localObject is PolicyAssociationConfig)
		{
			return null;
		}
		if (localObject is PolicyBindingSetConfig)
		{
			return ((PolicyBindingSetConfig)localObject).PolicyDefinitionConfigId;
		}
		if (localObject is PolicyRuleConfig)
		{
			return ((PolicyRuleConfig)localObject).PolicyDefinitionConfigId;
		}
		if (localObject is PolicyDefinitionConfig)
		{
			return localObject.Identity;
		}
		throw new NotSupportedException(string.Concat("object type ", localObject.GetType(), "is not supported"));
	}

	internal static Guid? GetParentObjectId(PolicyConfigurationBase deltaObject)
	{
		if (deltaObject == null || deltaObject is AssociationConfiguration)
		{
			return null;
		}
		if (deltaObject is BindingConfiguration)
		{
			return ((BindingConfiguration)deltaObject).PolicyId;
		}
		if (deltaObject is ScopeConfiguration)
		{
			return ((ScopeConfiguration)deltaObject).PolicyId;
		}
		if (deltaObject is RuleConfiguration)
		{
			return ((RuleConfiguration)deltaObject).ParentPolicyId;
		}
		if (deltaObject is PolicyConfiguration)
		{
			return deltaObject.ObjectId;
		}
		throw new NotSupportedException(string.Concat("object type ", deltaObject.GetType(), "is not supported"));
	}

	internal static Mode GetObjectMode(PolicyConfigBase localObject)
	{
		if (localObject is PolicyRuleConfig)
		{
			return ((PolicyRuleConfig)localObject).Mode;
		}
		if (localObject is PolicyDefinitionConfig)
		{
			return ((PolicyDefinitionConfig)localObject).Mode;
		}
		return Mode.Enforce;
	}

	internal static Mode GetObjectMode(PolicyConfigurationBase deltaObject)
	{
		if (deltaObject is RuleConfiguration)
		{
			RuleConfiguration ruleConfiguration = (RuleConfiguration)deltaObject;
			if (ruleConfiguration != null && ruleConfiguration.Mode.Changed)
			{
				return ruleConfiguration.Mode.Value;
			}
		}
		else if (deltaObject is PolicyConfiguration)
		{
			PolicyConfiguration policyConfiguration = (PolicyConfiguration)deltaObject;
			if (policyConfiguration != null && policyConfiguration.Mode.Changed)
			{
				return policyConfiguration.Mode.Value;
			}
		}
		else if (deltaObject is ScopeConfiguration)
		{
			ScopeConfiguration scopeConfiguration = (ScopeConfiguration)deltaObject;
			if (scopeConfiguration != null && scopeConfiguration.Mode.Changed)
			{
				return scopeConfiguration.Mode.Value;
			}
		}
		return Mode.Enforce;
	}

	protected static UnifiedPolicyStatus CreateErrorStatus(ConfigurationObjectType objectType, Guid objectId, Guid? parentObjectId, PolicyVersion objectVersion, Mode mode)
	{
		UnifiedPolicyStatus unifiedPolicyStatus = new UnifiedPolicyStatus();
		unifiedPolicyStatus.ObjectType = objectType;
		unifiedPolicyStatus.ObjectId = objectId;
		unifiedPolicyStatus.ParentObjectId = parentObjectId;
		unifiedPolicyStatus.Version = objectVersion;
		unifiedPolicyStatus.Mode = mode;
		return unifiedPolicyStatus;
	}

	protected virtual void InternalCallback(IAsyncResult ar)
	{
	}

	protected void CommitObjectWrapper(Action commitObjectDelegate, UnifiedPolicyStatus errorStatusInfo)
	{
		try
		{
			commitObjectDelegate();
		}
		catch (SyncAgentTransientException ex)
		{
			if (SyncJob.IsLastTry)
			{
				UnifiedPolicyStatus unifiedPolicyStatus = FillInErrorStatus(errorStatusInfo, ex);
				SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync Agent Publish Status", unifiedPolicyStatus.ToString(), null);
				SyncJob.PolicyConfigProvider.PublishStatus(new UnifiedPolicyStatus[1] { unifiedPolicyStatus });
				SyncJob.OnPolicyConfigCommitError(unifiedPolicyStatus, ex);
				SyncJob.Errors.Add(ex);
				SyncJob.MonitorEventTracker.ReportObjectLevelFailure(ex, errorStatusInfo.ObjectType, errorStatusInfo.ParentObjectId);
				return;
			}
			throw;
		}
		catch (Exception ex2)
		{
			UnifiedPolicyStatus unifiedPolicyStatus2 = FillInErrorStatus(errorStatusInfo, ex2);
			SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync Agent Publish Status", unifiedPolicyStatus2.ToString(), null);
			SyncJob.PolicyConfigProvider.PublishStatus(new UnifiedPolicyStatus[1] { unifiedPolicyStatus2 });
			SyncJob.Errors.Add((ex2 is SyncAgentPermanentException) ? (ex2 as SyncAgentPermanentException) : new SyncAgentPermanentException($"{errorStatusInfo.ObjectType} {(errorStatusInfo.ParentObjectId.HasValue ? errorStatusInfo.ParentObjectId.ToString() : string.Empty)}/{errorStatusInfo.ObjectId} {ex2.Message}", ex2, isPerObjectException: true));
			SyncJob.MonitorEventTracker.ReportObjectLevelFailure(ex2, errorStatusInfo.ObjectType, errorStatusInfo.ParentObjectId);
			SyncJob.OnPolicyConfigCommitError(unifiedPolicyStatus2, ex2);
		}
	}

	protected bool ShouldProcessDelta(PolicyConfigurationBase deltaObject)
	{
		if (deltaObject == null)
		{
			return true;
		}
		Workload workload = SyncJob.CurrentWorkItem.Workload;
		if ((deltaObject.Workload & workload) != workload)
		{
			switch (deltaObject.ObjectType)
			{
			case ConfigurationObjectType.Policy:
			case ConfigurationObjectType.Rule:
				return true;
			case ConfigurationObjectType.Association:
			case ConfigurationObjectType.Binding:
			case ConfigurationObjectType.Scope:
				SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync Object Skipped", string.Format(CultureInfo.InvariantCulture, "Unified Policy Sync Object Skipped for type {0} object {1} because it doesn't apply to the current workload", new object[2] { deltaObject.ObjectType, deltaObject.ObjectId }), null);
				return false;
			default:
				throw new NotSupportedException();
			}
		}
		return true;
	}

	protected void ProcessDelta(PolicyConfigurationBase deltaObject, Guid deltaObjectId, SyncChangeInfo changeInfo)
	{
		PolicyVersion policyVersion = null;
		if (deltaObject == null)
		{
			if (ChangeType.Delete != changeInfo.ChangeType)
			{
				SyncAgentTransientException ex = new SyncAgentTransientException(string.Concat("Due to ffo DB replica delay, the latest change of Object ", ChangeInfo.ObjectId.Value, " can not be retrieved. To be retried in the next sync cycle"), isPerObjectException: true);
				throw ex;
			}
			if (ConfigurationObjectType.Binding == ChangeInfo.ObjectType || ConfigurationObjectType.Scope == ChangeInfo.ObjectType)
			{
				SyncAgentTransientException ex2 = new SyncAgentTransientException(string.Concat("Due to ffo DB replica delay, the latest change of Object ", ChangeInfo.ObjectId.Value, " can not be retrieved. To be retried in the next sync cycle"), isPerObjectException: true);
				throw ex2;
			}
			policyVersion = SaveObject(deltaObject, ChangeInfo.ObjectType, deltaObjectId, isDelete: true);
		}
		else
		{
			bool flag = ChangeType.Delete == deltaObject.ChangeType;
			policyVersion = SaveObject(deltaObject, ChangeInfo.ObjectType, deltaObjectId, flag);
			PolicyVersion version = ChangeInfo.Version;
			if (ChangeInfo.ObjectId.HasValue && !flag && policyVersion != null && version != null && policyVersion.CompareTo(version) < 0)
			{
				SyncAgentTransientException ex3 = new SyncAgentTransientException(string.Concat("Due to ffo DB replica delay, the latest change of Object ", ChangeInfo.ObjectId.Value, " can not be retrieved. To be retried in the next sync cycle"), isPerObjectException: true);
				throw ex3;
			}
		}
	}

	protected PolicyConfigBase GetWrapper(ConfigurationObjectType objectType, Guid objectSearchId, PolicyConfigurationBase deltaObject)
	{
		switch (objectType)
		{
		case ConfigurationObjectType.Policy:
			if (deltaObject is PolicyConfiguration { PolicyScenario: PolicyScenario.Event } policyConfiguration)
			{
				return SyncJob.PolicyConfigProvider.GetWrapper<PolicyDefinitionConfig>(policyConfiguration.PolicyScenario, objectSearchId, SyncJob.MonitorEventTracker);
			}
			return SyncJob.PolicyConfigProvider.GetWrapper<PolicyDefinitionConfig>(objectSearchId, SyncJob.MonitorEventTracker);
		case ConfigurationObjectType.Rule:
			return SyncJob.PolicyConfigProvider.GetWrapper<PolicyRuleConfig>(objectSearchId, SyncJob.MonitorEventTracker);
		case ConfigurationObjectType.Binding:
		{
			IEnumerable<PolicyConfigBase> allWrapper = SyncJob.PolicyConfigProvider.GetAllWrapper<PolicyBindingSetConfig>(SyncJob.MonitorEventTracker, new Guid[1] { objectSearchId });
			if (allWrapper == null || !allWrapper.Any())
			{
				return null;
			}
			return allWrapper.FirstOrDefault((PolicyConfigBase bindingSet) => bindingSet.Workload == Workload.None || bindingSet.Workload.HasFlag(SyncJob.CurrentWorkItem.Workload));
		}
		case ConfigurationObjectType.Scope:
			return SyncJob.PolicyConfigProvider.GetWrapper<PolicyBindingSetConfig>(objectSearchId, SyncJob.MonitorEventTracker);
		case ConfigurationObjectType.Association:
			return SyncJob.PolicyConfigProvider.GetWrapper<PolicyAssociationConfig>(objectSearchId, SyncJob.MonitorEventTracker);
		default:
			throw new NotSupportedException();
		}
	}

	protected IEnumerable<PolicyConfigBase> GetAllWrapper(ConfigurationObjectType objectType, IEnumerable<Guid> policyIds = null)
	{
		return objectType switch
		{
			ConfigurationObjectType.Policy => SyncJob.PolicyConfigProvider.GetAllWrapper<PolicyDefinitionConfig>(SyncJob.MonitorEventTracker, policyIds), 
			ConfigurationObjectType.Rule => SyncJob.PolicyConfigProvider.GetAllWrapper<PolicyRuleConfig>(SyncJob.MonitorEventTracker, policyIds), 
			ConfigurationObjectType.Binding => SyncJob.PolicyConfigProvider.GetAllWrapper<PolicyBindingSetConfig>(SyncJob.MonitorEventTracker, policyIds), 
			ConfigurationObjectType.Association => SyncJob.PolicyConfigProvider.GetAllWrapper<PolicyAssociationConfig>(SyncJob.MonitorEventTracker, policyIds), 
			_ => throw new NotSupportedException(), 
		};
	}

	protected PolicyConfigBase NewBlankConfigInstanceWrapper(ConfigurationObjectType objectType, Guid objectId)
	{
		switch (objectType)
		{
		case ConfigurationObjectType.Policy:
			return SyncJob.PolicyConfigProvider.NewBlankConfigInstanceWrapper<PolicyDefinitionConfig>(objectId);
		case ConfigurationObjectType.Rule:
			return SyncJob.PolicyConfigProvider.NewBlankConfigInstanceWrapper<PolicyRuleConfig>(objectId);
		case ConfigurationObjectType.Binding:
		case ConfigurationObjectType.Scope:
			return SyncJob.PolicyConfigProvider.NewBlankConfigInstanceWrapper<PolicyBindingSetConfig>(objectId);
		case ConfigurationObjectType.Association:
			return SyncJob.PolicyConfigProvider.NewBlankConfigInstanceWrapper<PolicyAssociationConfig>(objectId);
		default:
			throw new NotSupportedException();
		}
	}

	protected void OnObjectDeleted(PolicyConfigBase obj)
	{
		OnObjectDeleted(obj.Identity);
		if (obj is PolicyBindingSetConfig)
		{
			MarkObjectSyncSuccessForBindingSet((PolicyBindingSetConfig)obj);
		}
		else
		{
			SyncJob.TenantInfo.MarkObjectSyncSuccess(obj.Identity, obj.Version);
		}
	}

	protected void OnObjectAddedOrUpdated(PolicyConfigBase obj)
	{
		if (IsFullSync)
		{
			LocalObjectList.Remove(obj.Identity);
		}
		if (obj is PolicyBindingSetConfig)
		{
			MarkObjectSyncSuccessForBindingSet((PolicyBindingSetConfig)obj);
		}
		else
		{
			SyncJob.TenantInfo.MarkObjectSyncSuccess(obj.Identity, obj.Version);
		}
	}

	protected void LogDeltaObjectFromMasterStore(PolicyConfigurationBase deltaObject)
	{
		if (deltaObject != null)
		{
			if (deltaObject is BindingConfiguration { AppliedScopes: not null } bindingConfiguration && bindingConfiguration.AppliedScopes.Changed)
			{
				IEnumerable<ScopeConfiguration>[] array = new IEnumerable<ScopeConfiguration>[2]
				{
					bindingConfiguration.AppliedScopes.RemovedValues,
					bindingConfiguration.AppliedScopes.ChangedValues
				};
				IEnumerable<ScopeConfiguration>[] array2 = array;
				foreach (IEnumerable<ScopeConfiguration> enumerable in array2)
				{
					if (enumerable == null)
					{
						continue;
					}
					foreach (ScopeConfiguration item in enumerable)
					{
						LogDeltaObjectFromMasterStore(item);
					}
				}
			}
			object wholeProperty = Utility.GetWholeProperty(deltaObject, "PolicyScenario");
			string text = ((wholeProperty != null) ? string.Format(CultureInfo.InvariantCulture, "; scenario: {0}.", new object[1] { wholeProperty.ToString() }) : string.Empty);
			object result;
			string text2 = (Utility.GetIncrementalProperty(deltaObject, "Mode", out result) ? string.Format(CultureInfo.InvariantCulture, "; mode: {0}.", new object[1] { result.ToString() }) : string.Empty);
			SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync Get Object From EOP", string.Format(CultureInfo.InvariantCulture, "Unified Policy Sync Get Object From EOP: type: {0}; object id: {1}; object version: {2} {3} {4} change type: {5} Workload {6}", deltaObject.ObjectType, deltaObject.ObjectId, (Guid)deltaObject.Version, text, text2, deltaObject.ChangeType, (int)deltaObject.Workload), null);
			SyncJob.TenantInfo.MarkObjectSyncStart(deltaObject);
			SyncJob.OnPolicyConfigReturnedFromMasterStore(deltaObject);
		}
		else
		{
			if (ChangeInfo.ObjectId.HasValue)
			{
				PolicyConfigurationBase syncedObject = ConstructBlankDeltaObject(ChangeInfo.ObjectType, ChangeInfo.ObjectId.Value);
				SyncJob.TenantInfo.MarkObjectSyncStart(syncedObject);
			}
			SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync ObjectSync Get Nothing From EOP", string.Format(CultureInfo.InvariantCulture, "Unified Policy Sync ObjectSync Get Nothing From EOP for {0} Object {1} of Version {2} of ChangeType {3}", ChangeInfo.ObjectType, ChangeInfo.ObjectId.HasValue ? ChangeInfo.ObjectId.Value.ToString() : string.Empty, (Guid)ChangeInfo.Version, ChangeInfo.ChangeType), null);
		}
	}

	protected void LogDeltaObjectCollectionFromMasterStore(PolicyChange policyChanges)
	{
		if (policyChanges == null || policyChanges.Changes == null || !policyChanges.Changes.Any())
		{
			SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync TypeSync Get Nothing From EOP", string.Format(CultureInfo.InvariantCulture, "Unified Policy Sync TypeSync Get Nothing From EOP for Type {0}", new object[1] { ChangeInfo.ObjectType }), null);
			return;
		}
		foreach (PolicyConfigurationBase change in policyChanges.Changes)
		{
			LogDeltaObjectFromMasterStore(change);
		}
	}

	private static PolicyConfigurationBase ConstructBlankDeltaObject(ConfigurationObjectType objType, Guid objId)
	{
		PolicyConfigurationBase policyConfigurationBase = null;
		policyConfigurationBase = objType switch
		{
			ConfigurationObjectType.Policy => new PolicyConfiguration(), 
			ConfigurationObjectType.Rule => new RuleConfiguration(), 
			ConfigurationObjectType.Binding => new BindingConfiguration(), 
			ConfigurationObjectType.Scope => new ScopeConfiguration(), 
			_ => throw new NotSupportedException(objType.ToString()), 
		};
		policyConfigurationBase.ObjectId = objId;
		policyConfigurationBase.Version = PolicyVersion.Empty;
		return policyConfigurationBase;
	}

	private void MarkObjectSyncSuccessForBindingSet(PolicyBindingSetConfig bindingSet)
	{
		IEnumerable<PolicyBindingConfig> appliedScopes = bindingSet.AppliedScopes;
		if (appliedScopes != null)
		{
			foreach (PolicyBindingConfig item in appliedScopes.Where((PolicyBindingConfig p) => p != null))
			{
				SyncJob.TenantInfo.MarkObjectSyncSuccess(item.Identity, item.Version);
			}
		}
		SyncJob.TenantInfo.MarkObjectSyncSuccess(bindingSet.Identity, bindingSet.Version);
	}

	private void OnObjectDeleted(Guid objId)
	{
		SyncJob.DeletedObjectList.Add(objId);
		if (IsFullSync)
		{
			LocalObjectList.Remove(objId);
		}
	}

	private PolicyVersion SaveObject(PolicyConfigurationBase deltaObject, ConfigurationObjectType objectType, Guid deltaObjectId, bool isDelete)
	{
		PolicyVersion result = null;
		PolicyConfigBase policyConfigBase = LoadObject(objectType, deltaObjectId, deltaObject);
		if (isDelete)
		{
			if (policyConfigBase != null)
			{
				policyConfigBase.Version = ((deltaObject != null) ? deltaObject.Version : PolicyVersion.Empty);
				SyncJob.PolicyConfigProvider.DeleteWrapper(policyConfigBase, OnObjectDeleted, SyncJob.MonitorEventTracker);
			}
			else
			{
				OnObjectDeleted(deltaObjectId);
				SyncJob.OnPolicyConfigDropped(deltaObject);
			}
		}
		else
		{
			PolicyConfigBase originalConfigObject;
			if (policyConfigBase == null)
			{
				policyConfigBase = NewBlankConfigInstanceWrapper(objectType, (objectType == ConfigurationObjectType.Scope) ? ((ScopeConfiguration)deltaObject).BindingId : deltaObjectId);
				originalConfigObject = null;
			}
			else
			{
				originalConfigObject = policyConfigBase.Clone();
			}
			PolicyVersion version = policyConfigBase.Version;
			result = version;
			if (null == version || (null != version && version.CompareTo(deltaObject.Version) <= 0))
			{
				deltaObject.MergeInto(policyConfigBase, ChangeInfo.ObjectId.HasValue, SyncJob.PolicyConfigProvider, ((SyncAgentContext)SyncJob.SyncAgentContext).BindingResolutionProvider);
				if (!string.IsNullOrEmpty(policyConfigBase.Name))
				{
					DeleteDupeNameObjectIfAny(policyConfigBase);
				}
				if (SyncJob.SyncAgentContext.SyncAgentConfig.WorkLoad != Workload.None)
				{
					policyConfigBase.Workload &= SyncJob.SyncAgentContext.SyncAgentConfig.WorkLoad;
				}
				SyncJob.PolicyConfigProvider.SaveWrapper(policyConfigBase, originalConfigObject, IsObjectAlreadyDeleted, OnObjectAddedOrUpdated, SyncJob.MonitorEventTracker);
				result = deltaObject.Version;
			}
			else if (IsFullSync)
			{
				LocalObjectList.Remove(policyConfigBase.Identity);
			}
		}
		return result;
	}

	private void DeleteDupeNameObjectIfAny(PolicyConfigBase objectToSave)
	{
		IEnumerable<PolicyConfigBase> enumerable = null;
		if (objectToSave is PolicyDefinitionConfig)
		{
			enumerable = SyncJob.PolicyConfigProvider.FindByName<PolicyDefinitionConfig>(objectToSave.Name);
		}
		else
		{
			if (!(objectToSave is PolicyRuleConfig))
			{
				return;
			}
			enumerable = SyncJob.PolicyConfigProvider.FindByNameAndPolicyDefinitionConfigId<PolicyRuleConfig>(objectToSave.Name, ((PolicyRuleConfig)objectToSave).PolicyDefinitionConfigId);
		}
		if (enumerable == null || !enumerable.Any())
		{
			return;
		}
		enumerable = enumerable.Where((PolicyConfigBase p) => p.Identity != objectToSave.Identity);
		foreach (PolicyConfigBase item in enumerable)
		{
			SyncJob.PolicyConfigProvider.DeleteWrapper(item, OnObjectDeleted, SyncJob.MonitorEventTracker);
		}
	}

	private PolicyConfigBase LoadObject(ConfigurationObjectType objectType, Guid objectId, PolicyConfigurationBase deltaObject)
	{
		if (IsFullSync)
		{
			if (ConfigurationObjectType.Binding == objectType)
			{
				PolicyConfigBase policyConfigBase = null;
				foreach (PolicyConfigBase value in LocalObjectList.Values)
				{
					PolicyBindingSetConfig policyBindingSetConfig = (PolicyBindingSetConfig)value;
					if (policyBindingSetConfig.PolicyDefinitionConfigId == ((BindingConfiguration)deltaObject).PolicyId)
					{
						policyConfigBase = policyBindingSetConfig;
						break;
					}
				}
				if (policyConfigBase != null)
				{
					LocalObjectList.Remove(policyConfigBase.Identity);
					policyConfigBase.Identity = deltaObject.ObjectId;
					LocalObjectList[policyConfigBase.Identity] = policyConfigBase;
				}
				return policyConfigBase;
			}
			if (!LocalObjectList.ContainsKey(objectId))
			{
				return null;
			}
			return LocalObjectList[objectId];
		}
		Guid objectSearchId = GetObjectSearchId(objectType, objectId, deltaObject);
		if (!(objectSearchId == Guid.Empty))
		{
			return GetWrapper(objectType, objectSearchId, deltaObject);
		}
		return null;
	}

	private Guid GetObjectSearchId(ConfigurationObjectType objectType, Guid objectId, PolicyConfigurationBase deltaObject)
	{
		if (ConfigurationObjectType.Binding == objectType)
		{
			if (deltaObject != null)
			{
				return ((BindingConfiguration)deltaObject).PolicyId;
			}
			return Guid.Empty;
		}
		if (ConfigurationObjectType.Scope == objectType)
		{
			if (deltaObject != null)
			{
				return ((ScopeConfiguration)deltaObject).PolicyId;
			}
			return Guid.Empty;
		}
		return objectId;
	}

	private bool IsObjectAlreadyDeleted(Guid id)
	{
		return SyncJob.DeletedObjectList.Contains(id);
	}

	private UnifiedPolicyStatus FillInErrorStatus(UnifiedPolicyStatus errorStatusInfo, Exception ex)
	{
		errorStatusInfo.TenantId = SyncJob.CurrentWorkItem.TenantContext.TenantId;
		errorStatusInfo.Workload = SyncJob.CurrentWorkItem.Workload;
		errorStatusInfo.ErrorCode = UnifiedPolicyErrorCode.InternalError;
		AdditionalDiagnostics additionalDiagnostics = new AdditionalDiagnostics(Environment.MachineName, ex);
		errorStatusInfo.AdditionalDiagnostics = additionalDiagnostics.Serialize();
		errorStatusInfo.WhenProcessedUTC = DateTime.UtcNow;
		return errorStatusInfo;
	}
}
