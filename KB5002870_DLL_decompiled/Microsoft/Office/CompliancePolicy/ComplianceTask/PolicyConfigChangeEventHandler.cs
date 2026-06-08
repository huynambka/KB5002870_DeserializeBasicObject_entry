using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

public class PolicyConfigChangeEventHandler
{
	private const string LoggingClientId = "PolicyConfigChangeEventHandler";

	private DarServiceProvider darServiceProvider;

	public PolicyConfigChangeEventHandler(DarServiceProvider provider)
	{
		darServiceProvider = provider;
	}

	public void EventHandler(object sender, PolicyConfigChangeEventArgs e)
	{
		string correlationId = ((e.PolicyConfig != null && e.PolicyConfig.Version != null) ? e.PolicyConfig.Version.InternalStorage.ToString() : null);
		if (e.ChangeType != ChangeType.Delete && e.ChangeType != ChangeType.Update)
		{
			darServiceProvider.ExecutionLog.LogError("PolicyConfigChangeEventHandler", null, correlationId, null, $"e.ChangeType not supported: {e.ChangeType}", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler0.ToString()));
			throw new ArgumentException($"e.ChangeType not supported: {e.ChangeType.ToString()}");
		}
		try
		{
			bool flag = false;
			if (!(sender is PolicyConfigProvider policyConfigProvider))
			{
				return;
			}
			BindingTask bindingTask = darServiceProvider.DarTaskFactory.CreateTask("Common.BindingApplication") as BindingTask;
			bindingTask.TenantId = policyConfigProvider.GetLocalOrganizationId();
			bindingTask.TaskSynchronizationOption = TaskSynchronizationOption.Serialize;
			bindingTask.WorkloadData = bindingTask.GetWorkloadDataFromWorkload();
			if (e.PolicyConfig is PolicyBindingSetConfig policyBindingSetConfig)
			{
				bindingTask.SetTriggerObject(policyBindingSetConfig, policyBindingSetConfig.PolicyDefinitionConfigId, ConfigurationObjectType.Binding, Mode.Enforce);
				flag = HandleBindingSet(policyBindingSetConfig, e, bindingTask, policyConfigProvider);
				bindingTask.TaskSynchronizationKey = policyBindingSetConfig.PolicyDefinitionConfigId.ToString();
			}
			else if (e.PolicyConfig is PolicyBindingConfig policyBindingConfig)
			{
				bindingTask.SetTriggerObject(policyBindingConfig, policyBindingConfig.PolicyDefinitionConfigId, ConfigurationObjectType.Scope, policyBindingConfig.Mode);
				flag = HandleBinding(policyBindingConfig, e, bindingTask, policyConfigProvider);
				bindingTask.TaskSynchronizationKey = policyBindingConfig.PolicyDefinitionConfigId.ToString();
			}
			else if (e.PolicyConfig is PolicyDefinitionConfig policyDefinitionConfig)
			{
				bindingTask.SetTriggerObject(policyDefinitionConfig, policyDefinitionConfig.Identity, ConfigurationObjectType.Policy, policyDefinitionConfig.Mode);
				flag = HandleDefinition(policyDefinitionConfig, e, bindingTask, policyConfigProvider);
				bindingTask.TaskSynchronizationKey = policyDefinitionConfig.Identity.ToString();
			}
			else if (e.PolicyConfig is PolicyRuleConfig policyRuleConfig)
			{
				bindingTask.SetTriggerObject(policyRuleConfig, policyRuleConfig.PolicyDefinitionConfigId, ConfigurationObjectType.Rule, policyRuleConfig.Mode);
				flag = HandleRule(policyRuleConfig, e, bindingTask, policyConfigProvider);
				bindingTask.TaskSynchronizationKey = policyRuleConfig.PolicyDefinitionConfigId.ToString();
			}
			if (bindingTask.GetCompletedBindings().Count() > 0)
			{
				foreach (UnifiedPolicyStatus completedBinding in bindingTask.GetCompletedBindings())
				{
					darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, correlationId, completedBinding.ToString(), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler17.ToString()));
				}
				if (bindingTask.Bindings.TriggerObjectStatus != null)
				{
					if (flag)
					{
						darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, correlationId, "Queueing Binding Task", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler1.ToString()));
					}
					else
					{
						darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, correlationId, "Queueing Binding Task despite no changes", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler1.ToString()));
					}
					DarTaskManager darTaskManager = new DarTaskManager(darServiceProvider);
					darTaskManager.Enqueue(bindingTask);
					e.Handled = true;
				}
			}
			else
			{
				darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, correlationId, "Not queueing anything from change", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler3.ToString()));
				e.Handled = false;
			}
		}
		catch (Exception exception)
		{
			darServiceProvider.ExecutionLog.LogError("PolicyConfigChangeEventHandler", null, correlationId, exception, "Unhandled exception in PolicyConfigChangeEventHandler.", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler14.ToString()));
			throw;
		}
	}

	private static bool ShouldProcessAddedBinding(PolicyScenario scenario, Workload workload, PolicyBindingConfig binding)
	{
		if (scenario == PolicyScenario.Dlp)
		{
			if (BindingTask.IsDarBasedDlp(scenario, workload))
			{
				return binding.IsExempt;
			}
			return false;
		}
		return true;
	}

	private static bool ShouldProcessRemovedBinding(PolicyScenario scenario, Workload workload, PolicyBindingConfig binding)
	{
		if (scenario == PolicyScenario.Dlp)
		{
			if (BindingTask.IsDarBasedDlp(scenario, workload))
			{
				return !binding.IsExempt;
			}
			return false;
		}
		return true;
	}

	private bool HandleBindingSet(PolicyBindingSetConfig bindingSet, PolicyConfigChangeEventArgs e, BindingTask bindingTask, PolicyConfigProvider provider)
	{
		bool result = false;
		PolicyDefinitionConfig definition = null;
		if (bindingTask.ChangeAffectsWorkload(bindingSet, e.ChangeType, provider, out definition))
		{
			if (bindingSet.AppliedScopes != null)
			{
				List<PolicyBindingConfig> list = new List<PolicyBindingConfig>(4);
				List<PolicyBindingConfig> list2 = new List<PolicyBindingConfig>(4);
				foreach (PolicyBindingConfig bindingConfig in bindingSet.AppliedScopes)
				{
					if ((bindingConfig.ObjectState == ChangeType.Add || bindingConfig.ObjectState == ChangeType.Update) && bindingConfig.Mode == Mode.Enforce)
					{
						if (ShouldProcessAddedBinding(definition.Scenario, definition.Workload, bindingConfig) && definition.Enabled && definition.Mode == Mode.Enforce)
						{
							list.Add(bindingConfig);
						}
						bindingTask.AddCompletedBinding(bindingConfig, bindingSet.PolicyDefinitionConfigId);
					}
					else if (bindingConfig.Mode != Mode.Enforce || bindingConfig.ObjectState == ChangeType.Delete)
					{
						if (ShouldProcessRemovedBinding(definition.Scenario, definition.Workload, bindingConfig) && (bindingConfig.ObjectState == ChangeType.Update || (bindingConfig.ObjectState == ChangeType.Delete && (bindingConfig.Scope == null || !bindingSet.AppliedScopes.Any((PolicyBindingConfig x) => x.Mode == Mode.Enforce && x.Scope != null && string.Equals(x.Scope.ImmutableIdentity, bindingConfig.Scope.ImmutableIdentity, StringComparison.OrdinalIgnoreCase))))))
						{
							list2.Add(bindingConfig);
						}
						bindingTask.AddCompletedBinding(bindingConfig, bindingSet.PolicyDefinitionConfigId);
					}
				}
				darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, bindingTask.CorrelationId, $"{list.Count.ToString()} scopes added, {list2.Count.ToString()} scopes removed", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler15.ToString()));
				result = UpdateBindingTaskForBindings(bindingTask, provider, list, list2, bindingSet.PolicyDefinitionConfigId);
			}
		}
		else
		{
			darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, bindingTask.CorrelationId, "Binding set change ignored", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler4.ToString()));
		}
		if (definition != null)
		{
			EnableTaskRecurrence(provider.GetLocalOrganizationId(), definition.Scenario, bindingSet);
		}
		return result;
	}

	private bool HandleBinding(PolicyBindingConfig binding, PolicyConfigChangeEventArgs e, BindingTask bindingTask, PolicyConfigProvider provider)
	{
		bool result = false;
		if (bindingTask.ChangeAffectsWorkload(binding, e.ChangeType, provider, out var policy))
		{
			List<PolicyBindingConfig> list = new List<PolicyBindingConfig>(4);
			if (binding.Mode != Mode.Enforce || binding.ObjectState == ChangeType.Delete)
			{
				if (ShouldProcessRemovedBinding(policy.Scenario, binding.Workload, binding))
				{
					list.Add(binding);
				}
				bindingTask.AddCompletedBinding(binding, binding.PolicyDefinitionConfigId);
			}
			darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, bindingTask.CorrelationId, $"{0} scopes added, {list.Count} scopes removed", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler15.ToString()));
			result = UpdateBindingTaskForBindings(bindingTask, provider, new List<PolicyBindingConfig>(4), list, binding.PolicyDefinitionConfigId);
		}
		else
		{
			darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, bindingTask.CorrelationId, "Binding change ignored", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler5.ToString()));
		}
		return result;
	}

	private bool HandleDefinition(PolicyDefinitionConfig definition, PolicyConfigChangeEventArgs e, BindingTask bindingTask, PolicyConfigProvider provider)
	{
		bool flag = false;
		if (bindingTask.ChangeAffectsWorkload(definition, e.ChangeType, provider))
		{
			IEnumerable<PolicyBindingSetConfig> enumerable = provider.FindByPolicyDefinitionConfigId<PolicyBindingSetConfig>(definition.Identity);
			IEnumerable<PolicyRuleConfig> enumerable2 = provider.FindByPolicyDefinitionConfigId<PolicyRuleConfig>(definition.Identity);
			if (enumerable != null && enumerable2 != null)
			{
				foreach (PolicyRuleConfig rule in enumerable2)
				{
					List<PolicyBindingConfig> list = new List<PolicyBindingConfig>(4);
					List<PolicyBindingConfig> list2 = new List<PolicyBindingConfig>(4);
					foreach (PolicyBindingSetConfig currentBindingSet in enumerable)
					{
						if (currentBindingSet.AppliedScopes == null)
						{
							continue;
						}
						if (definition.Scenario != PolicyScenario.Dlp)
						{
							IEnumerable<PolicyBindingConfig> enumerable3 = currentBindingSet.AppliedScopes.Where((PolicyBindingConfig x) => x.Mode == Mode.Enforce && ((x.Workload & rule.Workload) == x.Workload || (currentBindingSet.Workload & rule.Workload) == currentBindingSet.Workload));
							if (enumerable3 != null && enumerable3.Any())
							{
								if (definition.Enabled && definition.Mode == Mode.Enforce && rule.Enabled && rule.Mode == Mode.Enforce)
								{
									list.AddRange(enumerable3);
								}
								else if (!definition.Enabled || definition.Mode != Mode.Enforce)
								{
									list2.AddRange(enumerable3);
								}
							}
						}
						else if (rule.Mode == Mode.PendingDeletion || definition.Mode == Mode.PendingDeletion || !rule.Enabled || !definition.Enabled)
						{
							list2.AddRange(currentBindingSet.AppliedScopes.Where((PolicyBindingConfig p) => !p.IsExempt));
						}
					}
					darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, bindingTask.CorrelationId, $"{list.Count().ToString()} scopes added, {list2.Count().ToString()} scopes removed", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler16.ToString()));
					flag |= InternalUpdateBindingTask(bindingTask, definition, rule, list, list2, rule);
				}
			}
			else
			{
				darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, bindingTask.CorrelationId, "Policy Definition change ignored, no rules or bindings", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler6.ToString()));
			}
		}
		else
		{
			darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, bindingTask.CorrelationId, "Policy Definition change ignored", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler7.ToString()));
		}
		return flag;
	}

	private bool HandleRule(PolicyRuleConfig rule, PolicyConfigChangeEventArgs e, BindingTask bindingTask, PolicyConfigProvider provider)
	{
		bool result = false;
		PolicyDefinitionConfig policy = null;
		PolicyRuleConfig policyRuleConfig = e.OriginalPolicyConfig as PolicyRuleConfig;
		if (bindingTask.ChangeAffectsWorkload(rule, e.ChangeType, provider, policyRuleConfig, out policy))
		{
			if (policy != null)
			{
				IEnumerable<PolicyConfigBase> enumerable = provider.FindByPolicyDefinitionConfigId<PolicyBindingSetConfig>(policy.Identity);
				if (enumerable != null)
				{
					bool otherRulesExist = false;
					if (rule.Mode == Mode.PendingDeletion || !rule.Enabled)
					{
						if (policyRuleConfig == null)
						{
							policyRuleConfig = rule;
						}
						IEnumerable<PolicyRuleConfig> enumerable2 = provider.FindByPolicyDefinitionConfigId<PolicyRuleConfig>(policy.Identity);
						if (enumerable2 != null)
						{
							foreach (PolicyRuleConfig item in enumerable2)
							{
								if (item != null && item.Identity != rule.Identity && (item.Workload & rule.Workload) != Workload.None && item.Enabled && item.Mode == Mode.Enforce)
								{
									otherRulesExist = true;
									break;
								}
							}
						}
					}
					result = UpdateBindingTaskForRule(bindingTask, policy, rule, enumerable, e.ChangeType, otherRulesExist, policyRuleConfig);
				}
				else
				{
					darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, bindingTask.CorrelationId, "Policy rule change ignored, no binding sets", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler8.ToString()));
				}
			}
			else
			{
				darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, bindingTask.CorrelationId, "Policy rule change ignored, no rule definition", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler9.ToString()));
			}
		}
		else
		{
			darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, bindingTask.CorrelationId, "Policy rule change ignored", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler10.ToString()));
		}
		return result;
	}

	private bool UpdateBindingTaskForRule(BindingTask task, PolicyDefinitionConfig definition, PolicyRuleConfig rule, IEnumerable<PolicyConfigBase> bindingSets, ChangeType changeType, bool otherRulesExist, PolicyRuleConfig originalRule = null)
	{
		bool flag = false;
		Utility.CalculateWorkloadDelta(rule, originalRule, out var addedWorkloads, out var removedWorkloads);
		if (!addedWorkloads.HasValue && !removedWorkloads.HasValue)
		{
			addedWorkloads = rule.Workload;
		}
		foreach (PolicyBindingSetConfig bindingSet in bindingSets)
		{
			List<PolicyBindingConfig> list = new List<PolicyBindingConfig>(4);
			List<PolicyBindingConfig> list2 = new List<PolicyBindingConfig>(4);
			if (definition.Scenario != PolicyScenario.Dlp)
			{
				if ((changeType == ChangeType.Update || changeType == ChangeType.Add) && definition.Enabled && definition.Mode == Mode.Enforce && rule.Enabled && rule.Mode == Mode.Enforce)
				{
					foreach (PolicyBindingConfig appliedScope in bindingSet.AppliedScopes)
					{
						if (appliedScope.Mode == Mode.Enforce)
						{
							if (addedWorkloads.HasValue && (addedWorkloads.Value & appliedScope.Workload) == appliedScope.Workload)
							{
								list.Add(appliedScope);
							}
							else if (removedWorkloads.HasValue && (removedWorkloads.Value & appliedScope.Workload) == appliedScope.Workload)
							{
								list2.Add(appliedScope);
							}
						}
					}
				}
				else if (!otherRulesExist && (!rule.Enabled || rule.Mode != Mode.Enforce))
				{
					IEnumerable<PolicyBindingConfig> enumerable = bindingSet.AppliedScopes.Where((PolicyBindingConfig x) => (rule.Workload & x.Workload) == x.Workload);
					if (enumerable != null && enumerable.Any())
					{
						list2.AddRange(enumerable);
					}
				}
			}
			else if (rule.Mode == Mode.PendingDeletion || definition.Mode == Mode.PendingDeletion || !rule.Enabled || !definition.Enabled)
			{
				list2.AddRange(bindingSet.AppliedScopes.Where((PolicyBindingConfig p) => !p.IsExempt));
			}
			else if (removedWorkloads.HasValue)
			{
				list2.AddRange(bindingSet.AppliedScopes.Where((PolicyBindingConfig p) => !p.IsExempt && (p.Workload & removedWorkloads.Value) == p.Workload));
			}
			darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, task.CorrelationId, $"{list.Count().ToString()} scopes added, {list2.Count().ToString()} scopes removed", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler16.ToString()));
			flag = InternalUpdateBindingTask(task, definition, rule, list, list2, originalRule) || flag;
		}
		return flag;
	}

	private bool UpdateBindingTaskForBindings(BindingTask task, PolicyConfigProvider provider, IEnumerable<PolicyBindingConfig> scopesToAdd, IEnumerable<PolicyBindingConfig> scopesToRemove, Guid definitionId)
	{
		bool flag = false;
		PolicyDefinitionConfig policyDefinitionConfig = provider.FindByIdentity<PolicyDefinitionConfig>(definitionId);
		if (policyDefinitionConfig != null)
		{
			IEnumerable<PolicyConfigBase> enumerable = provider.FindByPolicyDefinitionConfigId<PolicyRuleConfig>(definitionId);
			if (enumerable != null)
			{
				foreach (PolicyRuleConfig rule in enumerable)
				{
					PolicyRuleConfig rule2 = rule;
					Func<PolicyBindingConfig, bool> predicate = (PolicyBindingConfig scope) => (scope.Workload & rule.Workload) == scope.Workload && rule.Enabled && rule.Mode == Mode.Enforce;
					flag = InternalUpdateBindingTask(task, policyDefinitionConfig, rule2, scopesToAdd.Where(predicate), scopesToRemove.Where((PolicyBindingConfig scope) => (scope.Workload & rule.Workload) == scope.Workload), rule) || flag;
				}
			}
			else
			{
				darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, task.CorrelationId, "Change ignored, no rules", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler11.ToString()));
			}
		}
		else
		{
			darServiceProvider.ExecutionLog.LogInformation("PolicyConfigChangeEventHandler", null, task.CorrelationId, "Change ignored, no policy definition", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.PolicyConfigChangeEventHandler13.ToString()));
		}
		return flag;
	}

	private bool InternalUpdateBindingTask(BindingTask task, PolicyDefinitionConfig definition, PolicyRuleConfig rule, IEnumerable<PolicyBindingConfig> scopesToAdd, IEnumerable<PolicyBindingConfig> scopesToRemove, PolicyRuleConfig originalRule = null)
	{
		bool result = false;
		if (definition.Enabled && definition.Mode == Mode.Enforce && rule.Enabled && rule.Mode == Mode.Enforce)
		{
			foreach (PolicyBindingConfig item in scopesToAdd)
			{
				task.InsertBindingToAdd(definition, rule, item);
				result = true;
			}
		}
		foreach (PolicyBindingConfig item2 in scopesToRemove)
		{
			task.InsertBindingToRemove(definition, rule, item2, originalRule);
			result = true;
		}
		return result;
	}

	private void EnableTaskRecurrence(string tenantId, PolicyScenario scenario, PolicyBindingSetConfig bindingSet)
	{
		if (ShouldEnableTaskRecurrence(scenario, bindingSet))
		{
			if (EnableTaskRecurrence(tenantId, "Common.TaskGenerator"))
			{
				EnqueueTaskGeneratorTask(tenantId);
			}
			EnableTaskRecurrence(tenantId, GetTaskTypeForScenario(scenario));
		}
		else
		{
			darServiceProvider.ExecutionLog.LogOneEntry(ExecutionLog.EventType.Information, DarExecutionLogClientIDs.PolicyConfigChangeEventHandler21.ToString(), null, "Not enabling Recurrence as it is not required");
		}
	}

	private bool EnableTaskRecurrence(string tenantId, string taskType)
	{
		DarTaskAggregate darTaskAggregate = darServiceProvider.DarTaskAggregateProvider.Find(tenantId, taskType);
		if (darTaskAggregate == null)
		{
			darServiceProvider.ExecutionLog.LogOneEntry(ExecutionLog.EventType.Error, DarExecutionLogClientIDs.PolicyConfigChangeEventHandler18.ToString(), null, "Error when enabling TaskRecurrence: Unable to find Task Aggregate for TaskType: {0}", taskType);
			return false;
		}
		if (darTaskAggregate.RecurrenceType == RecurrenceType.None)
		{
			darServiceProvider.ExecutionLog.LogOneEntry(ExecutionLog.EventType.Information, DarExecutionLogClientIDs.PolicyConfigChangeEventHandler19.ToString(), null, "Enabling Recurrence for TaskType : {0}", taskType);
			darTaskAggregate.RecurrenceType = RecurrenceType.Recurrent;
			darServiceProvider.DarTaskAggregateProvider.Save(darTaskAggregate);
			return true;
		}
		darServiceProvider.ExecutionLog.LogOneEntry(ExecutionLog.EventType.Information, DarExecutionLogClientIDs.PolicyConfigChangeEventHandler20.ToString(), null, "Recurrence for TaskType : {0} is already enabled", taskType);
		return false;
	}

	private void EnqueueTaskGeneratorTask(string tenantId)
	{
		DarTask darTask = darServiceProvider.DarTaskFactory.CreateTask("Common.TaskGenerator");
		darTask.MinTaskScheduleTime = DateTime.UtcNow;
		darTask.TenantId = tenantId;
		darTask.TaskSynchronizationOption = TaskSynchronizationOption.Serialize;
		darTask.TaskSynchronizationKey = "Common.TaskGenerator";
		darServiceProvider.DarTaskQueue.Enqueue(darTask);
		darServiceProvider.ExecutionLog.LogOneEntry(ExecutionLog.EventType.Information, DarExecutionLogClientIDs.PolicyConfigChangeEventHandler22.ToString(), null, "Enqueued TaskGenerator Task");
	}

	private bool ShouldEnableTaskRecurrence(PolicyScenario scenario, PolicyBindingSetConfig bindingSet)
	{
		switch (scenario)
		{
		case PolicyScenario.Retention:
		case PolicyScenario.Hold:
		case PolicyScenario.CaseHold:
			return false;
		case PolicyScenario.Dlp:
			return BindingTask.IsDarBasedDlp(scenario, bindingSet.Workload);
		default:
			return true;
		}
	}

	private string GetTaskTypeForScenario(PolicyScenario scenario)
	{
		switch (scenario)
		{
		case PolicyScenario.Retention:
		case PolicyScenario.Hold:
		case PolicyScenario.CaseHold:
			return "Common.Retention";
		case PolicyScenario.Dlp:
			return "Common.DLPApplication";
		default:
			return string.Empty;
		}
	}
}
