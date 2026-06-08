using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.PolicySync;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public abstract class PolicyConfigProvider : IDisposable
{
	private readonly ExecutionLog logProvider;

	private bool isDisposed;

	public event PolicyConfigChangeEventHandler PolicyConfigChanged;

	internal event Action<PolicyConfigBase> PolicyConfigCommitted;

	internal event Action<PolicyConfigBase> PolicyApplicationChangeScheduled;

	public PolicyConfigProvider()
		: this(null)
	{
	}

	public PolicyConfigProvider(ExecutionLog logProvider)
	{
		this.logProvider = logProvider;
	}

	public void LogOneEntry(string tenantId, ExecutionLog.EventType eventType, string objectType, string contextData, Exception exception)
	{
		if (logProvider != null)
		{
			logProvider.LogOneEntry("PolicyConfigProvider", tenantId, GetHashCode().ToString(), eventType, objectType, contextData, exception);
		}
	}

	public void LogOneEntry(ExecutionLog.EventType eventType, string contextData, Exception exception)
	{
		LogOneEntry(string.Empty, eventType, string.Empty, contextData, exception);
	}

	public string GetLocalOrganizationId()
	{
		CheckDispose();
		string organizationId = null;
		WrapKnownException(delegate
		{
			organizationId = InternalGetLocalOrganizationId();
		});
		return organizationId;
	}

	public T FindByIdentity<T>(Guid identity) where T : PolicyConfigBase
	{
		CheckDispose();
		T config = null;
		WrapKnownException(delegate
		{
			config = InternalFindByIdentity<T>(identity);
			if (config != null)
			{
				config.ResetChangeTracking();
			}
		});
		return config;
	}

	public T FindByIdentity<T>(Guid identity, PolicyScenario? policyScenario) where T : PolicyConfigBase
	{
		CheckDispose();
		T config = null;
		WrapKnownException(delegate
		{
			config = InternalFindByIdentity<T>(identity, policyScenario);
			if (config != null)
			{
				config.ResetChangeTracking();
			}
		});
		return config;
	}

	public IEnumerable<T> FindByName<T>(string name) where T : PolicyConfigBase
	{
		return FindByName<T>(name, null);
	}

	public IEnumerable<T> FindByName<T>(string name, PolicyScenario? policyScenario) where T : PolicyConfigBase
	{
		CheckDispose();
		IEnumerable<T> configs = null;
		WrapKnownException(delegate
		{
			configs = InternalFindByName<T>(name, policyScenario);
			ResetChangeTrackingForCollection(configs);
		});
		return configs;
	}

	public IEnumerable<T> FindByNameAndPolicyDefinitionConfigId<T>(string name, Guid policyDefinitionConfigId) where T : PolicyConfigBase
	{
		ArgumentValidator.ThrowIfNullOrEmpty("name", name);
		CheckDispose();
		IEnumerable<T> configs = null;
		WrapKnownException(delegate
		{
			configs = InternalFindByNameAndPolicyDefinitionConfigId<T>(name, policyDefinitionConfigId);
			ResetChangeTrackingForCollection(configs);
		});
		return configs;
	}

	public IEnumerable<T> FindByPolicyDefinitionConfigId<T>(Guid policyDefinitionConfigId) where T : PolicyConfigBase
	{
		CheckDispose();
		IEnumerable<T> configs = null;
		WrapKnownException(delegate
		{
			configs = InternalFindByPolicyDefinitionConfigId<T>(policyDefinitionConfigId);
			ResetChangeTrackingForCollection(configs);
		});
		return configs;
	}

	public Dictionary<int, IEnumerable<PolicyBindingConfig>> FindPolicyBindingConfigsByContainer(ComplianceItemContainer itemContainer)
	{
		CheckDispose();
		Dictionary<int, IEnumerable<PolicyBindingConfig>> bindingDictionary = null;
		WrapKnownException(delegate
		{
			bindingDictionary = InternalFindPolicyBindingConfigsByContainer(itemContainer);
			if (bindingDictionary != null)
			{
				foreach (IEnumerable<PolicyBindingConfig> value in bindingDictionary.Values)
				{
					ResetChangeTrackingForCollection(value);
				}
			}
		});
		return bindingDictionary;
	}

	public IEnumerable<PolicyBindingConfig> FindPolicyBindingConfigsByScopes(IEnumerable<string> scopes)
	{
		CheckDispose();
		IEnumerable<PolicyBindingConfig> bindingConfigs = null;
		WrapKnownException(delegate
		{
			bindingConfigs = InternalFindPolicyBindingConfigsByScopes(scopes);
			ResetChangeTrackingForCollection(bindingConfigs);
		});
		return bindingConfigs;
	}

	public PolicyAssociationConfig FindPolicyAssociationConfigByScope(string scope)
	{
		CheckDispose();
		PolicyAssociationConfig associationConfig = null;
		WrapKnownException(delegate
		{
			associationConfig = InternalFindPolicyAssociationConfigByScope(scope);
			if (associationConfig != null)
			{
				associationConfig.ResetChangeTracking();
			}
		});
		return associationConfig;
	}

	public PolicyAssociationConfig FindPolicyAssociationConfigByContainer(ComplianceItemContainer itemContainer)
	{
		CheckDispose();
		PolicyAssociationConfig associationConfig = null;
		WrapKnownException(delegate
		{
			associationConfig = InternalFindPolicyAssociationConfigByContainer(itemContainer);
			if (associationConfig != null)
			{
				associationConfig.ResetChangeTracking();
			}
		});
		return associationConfig;
	}

	public void Save(PolicyConfigBase instance)
	{
		Save(instance, null);
	}

	public void Save(PolicyConfigBase instance, PolicyConfigBase originalObject)
	{
		CheckDispose();
		ArgumentValidator.ThrowIfNull("instance", instance);
		WrapKnownException(delegate
		{
			string name = instance.GetType().Name;
			object wholeProperty = Utility.GetWholeProperty(instance, "Scenario");
			string text = ((wholeProperty != null) ? string.Format(CultureInfo.InvariantCulture, "Scenario: {0}.", new object[1] { wholeProperty.ToString() }) : string.Empty);
			LogOneEntry(string.Empty, ExecutionLog.EventType.Information, name, string.Format(CultureInfo.InvariantCulture, "Begin Save: {0}. {1}", new object[2] { instance.Identity, text }), null);
			InternalSave(instance);
			LogOneEntry(string.Empty, ExecutionLog.EventType.Information, name, string.Format(CultureInfo.InvariantCulture, "Begin Save Change Event: {0}. {1}", new object[2] { instance.Identity, text }), null);
			OnPolicyConfigChanged(new PolicyConfigChangeEventArgs(this, instance, ChangeType.Update, originalObject));
			instance.ResetChangeTracking();
			LogOneEntry(string.Empty, ExecutionLog.EventType.Information, name, string.Format(CultureInfo.InvariantCulture, "End Save: {0}. {1}", new object[2] { instance.Identity, text }), null);
		});
	}

	public void Delete(PolicyConfigBase instance)
	{
		CheckDispose();
		ArgumentValidator.ThrowIfNull("instance", instance);
		WrapKnownException(delegate
		{
			string name = instance.GetType().Name;
			object wholeProperty = Utility.GetWholeProperty(instance, "Scenario");
			string text = ((wholeProperty != null) ? string.Format(CultureInfo.InvariantCulture, "Scenario: {0}.", new object[1] { wholeProperty.ToString() }) : string.Empty);
			LogOneEntry(string.Empty, ExecutionLog.EventType.Information, name, string.Format(CultureInfo.InvariantCulture, "Begin Delete: {0}. {1}", new object[2] { instance.Identity, text }), null);
			InternalDelete(instance);
			if (this.PolicyConfigCommitted != null)
			{
				this.PolicyConfigCommitted(instance);
			}
			instance.MarkAsDeleted();
			LogOneEntry(string.Empty, ExecutionLog.EventType.Information, name, string.Format(CultureInfo.InvariantCulture, "End Delete: {0}. {1}", new object[2] { instance.Identity, text }), null);
		});
	}

	public void PublishStatus(IEnumerable<UnifiedPolicyStatus> statusUpdateNotifications)
	{
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("statusUpdateNotifications", statusUpdateNotifications);
		CheckDispose();
		WrapKnownException(delegate
		{
			IEnumerable<UnifiedPolicyStatus> enumerable = SplitStatusesIfNecessary(statusUpdateNotifications);
			if (enumerable.Any())
			{
				InternalPublishStatus(enumerable);
			}
			else
			{
				LogOneEntry(ExecutionLog.EventType.Information, "No status to report, or all status.Workload is Workload.None", null);
			}
		});
	}

	public void PublishMonitoringStatus(IEnumerable<PublishMonitoringStatus> monitoringStatuses, IPolicySyncWebserviceClient syncSvcClient, string partnerName)
	{
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("monitoringStatuses", monitoringStatuses);
		ArgumentValidator.ThrowIfNull("syncSvcClient", syncSvcClient);
		CheckDispose();
		PublishMonitoringStatus[] array = SplitStatusesIfNecessary(monitoringStatuses).ToArray();
		LogMonitoringStatusesToPublish(array);
		for (int i = 0; i < array.Length; i += 100)
		{
			IEnumerable<PublishMonitoringStatus> enumerable = array.Subset(i, 100);
			if (enumerable.Any())
			{
				try
				{
					InternalPublishMonitoringStatus(enumerable, syncSvcClient, partnerName);
				}
				catch (SyncAgentExceptionBase exception)
				{
					LogOneEntry(ExecutionLog.EventType.Error, "PublishMonitoringStatus", exception);
				}
			}
		}
	}

	public T NewBlankConfigInstance<T>() where T : PolicyConfigBase
	{
		CheckDispose();
		T config = null;
		WrapKnownException(delegate
		{
			config = InternalNewBlankConfigInstance<T>();
		});
		return config;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal static IEnumerable<T> SplitStatusesIfNecessary<T>(IEnumerable<T> statuses)
	{
		IEnumerable<object> enumerable = (IEnumerable<object>)statuses;
		List<T> list = new List<T>(4);
		foreach (dynamic item in enumerable)
		{
			IEnumerable<Workload> enumerable2 = CommonUtility.GetWorkloadsFromEnum(item.Workload);
			if (enumerable2.Count() == 1)
			{
				list.Add(item);
				continue;
			}
			foreach (Workload item2 in enumerable2)
			{
				dynamic val = item.Clone();
				val.Workload = item2;
				list.Add(val);
			}
		}
		return list;
	}

	internal void LogMonitoringStatusesToPublish(IEnumerable<PublishMonitoringStatus> statuses)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"Unified Policy Monitoring Status Publish Details: Count: {statuses.Count()}; Objects: ");
		foreach (PublishMonitoringStatus status in statuses)
		{
			stringBuilder.Append($"{status.ToString()};");
		}
		LogOneEntry(ExecutionLog.EventType.Information, stringBuilder.ToString(), null);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!isDisposed && disposing)
		{
			isDisposed = true;
		}
	}

	protected void CheckDispose()
	{
		if (isDisposed)
		{
			throw new ObjectDisposedException(ToString());
		}
	}

	protected abstract string InternalGetLocalOrganizationId();

	protected abstract T InternalFindByIdentity<T>(Guid identity) where T : PolicyConfigBase;

	protected virtual T InternalFindByIdentity<T>(Guid identity, PolicyScenario? policyScenario) where T : PolicyConfigBase
	{
		return InternalFindByIdentity<T>(identity);
	}

	protected abstract IEnumerable<T> InternalFindByName<T>(string name, PolicyScenario? policyScenario) where T : PolicyConfigBase;

	protected abstract IEnumerable<T> InternalFindByNameAndPolicyDefinitionConfigId<T>(string name, Guid policyDefinitionConfigId) where T : PolicyConfigBase;

	protected virtual IEnumerable<T> InternalFindByPolicyDefinitionConfigId<T>(Guid policyDefinitionConfigId) where T : PolicyConfigBase
	{
		if (typeof(PolicyBindingSetConfig).IsAssignableFrom(typeof(T)))
		{
			IEnumerable<PolicyBindingConfig> enumerable = FindByPolicyDefinitionConfigId<PolicyBindingConfig>(policyDefinitionConfigId);
			if (enumerable == null || !enumerable.Any())
			{
				return null;
			}
			PolicyBindingSetConfig policyBindingSetConfig = NewBlankConfigInstance<PolicyBindingSetConfig>();
			policyBindingSetConfig.Identity = Guid.NewGuid();
			policyBindingSetConfig.PolicyDefinitionConfigId = policyDefinitionConfigId;
			policyBindingSetConfig.AppliedScopes = enumerable;
			policyBindingSetConfig.Version = PolicyVersion.Empty;
			policyBindingSetConfig.ResetChangeTracking();
			return new T[1] { policyBindingSetConfig as T };
		}
		throw new InvalidOperationException();
	}

	protected abstract IEnumerable<PolicyBindingConfig> InternalFindPolicyBindingConfigsByScopes(IEnumerable<string> scopes);

	protected abstract Dictionary<int, IEnumerable<PolicyBindingConfig>> InternalFindPolicyBindingConfigsByContainer(ComplianceItemContainer itemContainer);

	protected abstract PolicyAssociationConfig InternalFindPolicyAssociationConfigByContainer(ComplianceItemContainer itemContainer);

	protected abstract PolicyAssociationConfig InternalFindPolicyAssociationConfigByScope(string scope);

	protected virtual void InternalSave(PolicyConfigBase instance)
	{
		if (instance is PolicyBindingSetConfig)
		{
			PolicyBindingSetConfig policyBindingSetConfig = instance as PolicyBindingSetConfig;
			if (policyBindingSetConfig.AppliedScopes == null)
			{
				return;
			}
			{
				foreach (PolicyBindingConfig item in policyBindingSetConfig.AppliedScopes.Where((PolicyBindingConfig b) => b.ObjectState != ChangeType.None))
				{
					if (item.ObjectState == ChangeType.Delete)
					{
						InternalDelete(item);
					}
					else
					{
						InternalSave(item);
					}
					if (this.PolicyConfigCommitted != null)
					{
						this.PolicyConfigCommitted(item);
					}
				}
				return;
			}
		}
		throw new InvalidOperationException();
	}

	protected virtual void InternalDelete(PolicyConfigBase instance)
	{
		if (instance is PolicyBindingSetConfig)
		{
			PolicyBindingSetConfig policyBindingSetConfig = instance as PolicyBindingSetConfig;
			if (policyBindingSetConfig.AppliedScopes == null)
			{
				return;
			}
			{
				foreach (PolicyBindingConfig appliedScope in policyBindingSetConfig.AppliedScopes)
				{
					InternalDelete(appliedScope);
					if (this.PolicyConfigCommitted != null)
					{
						this.PolicyConfigCommitted(appliedScope);
					}
				}
				return;
			}
		}
		throw new InvalidOperationException();
	}

	protected abstract void InternalPublishStatus(IEnumerable<UnifiedPolicyStatus> statusUpdateNotifications);

	protected virtual void InternalPublishMonitoringStatus(IEnumerable<PublishMonitoringStatus> monitoringStatuses, IPolicySyncWebserviceClient syncSvcClient, string partnerName)
	{
	}

	protected virtual T InternalNewBlankConfigInstance<T>() where T : PolicyConfigBase
	{
		if (typeof(T).Equals(typeof(PolicyDefinitionConfig)))
		{
			return new PolicyDefinitionConfig() as T;
		}
		if (typeof(T).Equals(typeof(PolicyRuleConfig)))
		{
			return new PolicyRuleConfig() as T;
		}
		if (typeof(T).Equals(typeof(PolicyBindingConfig)))
		{
			return new PolicyBindingConfig() as T;
		}
		if (typeof(T).Equals(typeof(PolicyBindingSetConfig)))
		{
			return new PolicyBindingSetConfig() as T;
		}
		if (typeof(T).Equals(typeof(PolicyAssociationConfig)))
		{
			return new PolicyAssociationConfig() as T;
		}
		throw new InvalidOperationException();
	}

	protected void WrapKnownException(Action dowork)
	{
		try
		{
			dowork();
		}
		catch (Exception ex)
		{
			if (IsTransientException(ex) || ex is DarApplicationException)
			{
				bool flag = IsPerObjectException(ex);
				LogOneEntry(ExecutionLog.EventType.Warning, $"Known transient exception, per object:{flag}.", ex);
				throw new PolicyConfigProviderTransientException(ex.Message, ex, flag);
			}
			if (IsPermanentException(ex))
			{
				bool flag2 = IsPerObjectException(ex);
				LogOneEntry(ExecutionLog.EventType.Warning, $"Known permanent exception, per object:{flag2}.", ex);
				throw new PolicyConfigProviderPermanentException(ex.Message, ex, flag2);
			}
			LogOneEntry(ExecutionLog.EventType.Error, "Unhandled Exception", ex);
			throw;
		}
	}

	protected virtual bool IsPerObjectException(Exception exception)
	{
		return false;
	}

	protected virtual bool IsTransientException(Exception exception)
	{
		return false;
	}

	protected virtual bool IsPermanentException(Exception exception)
	{
		return false;
	}

	protected void OnPolicyConfigChanged(PolicyConfigChangeEventArgs e)
	{
		if (this.PolicyConfigCommitted != null)
		{
			this.PolicyConfigCommitted(e.PolicyConfig);
		}
		if (this.PolicyConfigChanged != null)
		{
			this.PolicyConfigChanged(this, e);
		}
		if (e.PolicyConfig is PolicyBindingSetConfig)
		{
			PolicyBindingSetConfig policyBindingSetConfig = e.PolicyConfig as PolicyBindingSetConfig;
			if (policyBindingSetConfig.AppliedScopes != null)
			{
				foreach (PolicyBindingConfig item in policyBindingSetConfig.AppliedScopes.Where((PolicyBindingConfig b) => b.ObjectState != ChangeType.None))
				{
					if (this.PolicyApplicationChangeScheduled != null)
					{
						this.PolicyApplicationChangeScheduled(item);
					}
				}
			}
		}
		if (this.PolicyApplicationChangeScheduled != null)
		{
			this.PolicyApplicationChangeScheduled(e.PolicyConfig);
		}
	}

	private void ResetChangeTrackingForCollection<T>(IEnumerable<T> objects) where T : PolicyConfigBase
	{
		if (objects == null)
		{
			return;
		}
		foreach (T @object in objects)
		{
			T current = @object;
			current.ResetChangeTracking();
		}
	}
}
