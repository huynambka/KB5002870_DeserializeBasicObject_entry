using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

public class ComplianceService
{
	public class PolicyApplicationContext
	{
		public DateTime? PolicyLastModifiedUtc { get; set; }

		public HostStateProvider HostStateProvider { get; set; }

		internal ComplianceItemContainer Root { get; set; }

		internal PolicyConfigProvider PolicyStore { get; set; }

		internal EffectiveRules ParentRules { get; set; }

		internal EffectiveRules RulesFromTemplate { get; set; }
	}

	internal class EffectiveRules
	{
		private static readonly List<PolicyScenario> NonOverrideBindingScenarios = new List<PolicyScenario>(2)
		{
			PolicyScenario.Hold,
			PolicyScenario.CaseHold
		};

		private Dictionary<PolicyScenario, List<PolicyRuleConfig>> rulesForScenario;

		internal Dictionary<PolicyScenario, List<PolicyRuleConfig>> RulesForScenario
		{
			get
			{
				if (rulesForScenario == null)
				{
					rulesForScenario = new Dictionary<PolicyScenario, List<PolicyRuleConfig>>();
					foreach (Tuple<int, List<PolicyRuleConfig>> value in RulesForAssociationOrBinding.Values)
					{
						foreach (PolicyRuleConfig item in value.Item2)
						{
							PolicyScenario scenario = item.Scenario;
							if (!ScenariosExempted.Contains(scenario))
							{
								if (!rulesForScenario.ContainsKey(scenario))
								{
									rulesForScenario[scenario] = new List<PolicyRuleConfig>(4);
								}
								if (!rulesForScenario[scenario].Contains(item))
								{
									rulesForScenario[scenario].Add(item);
								}
							}
						}
					}
				}
				return rulesForScenario;
			}
		}

		internal HashSet<PolicyScenario> ScenariosExempted { get; set; }

		private Dictionary<Guid, Tuple<int, List<PolicyRuleConfig>>> RulesForAssociationOrBinding { get; set; }

		internal EffectiveRules()
		{
			RulesForAssociationOrBinding = new Dictionary<Guid, Tuple<int, List<PolicyRuleConfig>>>();
			ScenariosExempted = new HashSet<PolicyScenario>();
		}

		internal void Add(PolicyRuleConfig rule, int depth, Guid? policyAssociationOrBindingId)
		{
			Guid key = (policyAssociationOrBindingId.HasValue ? policyAssociationOrBindingId.Value : Guid.Empty);
			if (!RulesForAssociationOrBinding.ContainsKey(key) || (RulesForAssociationOrBinding[key].Item1 > depth && !NonOverrideBindingScenarios.Contains(rule.Scenario)))
			{
				RulesForAssociationOrBinding[key] = new Tuple<int, List<PolicyRuleConfig>>(depth, new List<PolicyRuleConfig>(4));
			}
			if (RulesForAssociationOrBinding[key].Item1 == depth || NonOverrideBindingScenarios.Contains(rule.Scenario))
			{
				if (!RulesForAssociationOrBinding[key].Item2.Contains(rule))
				{
					RulesForAssociationOrBinding[key].Item2.Add(rule);
				}
				rulesForScenario = null;
			}
		}

		internal void Exempt(PolicyScenario scenario)
		{
			if (!ScenariosExempted.Contains(scenario))
			{
				ScenariosExempted.Add(scenario);
				rulesForScenario = null;
			}
		}

		internal void Merge(EffectiveRules rulesToMerge)
		{
			foreach (Guid key in rulesToMerge.RulesForAssociationOrBinding.Keys)
			{
				if (RulesForAssociationOrBinding.ContainsKey(key))
				{
					int item = rulesToMerge.RulesForAssociationOrBinding[key].Item1;
					int item2 = RulesForAssociationOrBinding[key].Item1;
					List<PolicyRuleConfig> list = new List<PolicyRuleConfig>(8);
					Dictionary<PolicyScenario, List<PolicyRuleConfig>> rulesToMergeDict = new Dictionary<PolicyScenario, List<PolicyRuleConfig>>(rulesToMerge.RulesForScenario);
					Dictionary<PolicyScenario, List<PolicyRuleConfig>> currentRulesDict = new Dictionary<PolicyScenario, List<PolicyRuleConfig>>(RulesForScenario);
					if (item == item2)
					{
						list = rulesToMerge.RulesForAssociationOrBinding[key].Item2.Union(RulesForAssociationOrBinding[key].Item2).ToList();
					}
					else
					{
						Dictionary<PolicyScenario, List<PolicyRuleConfig>> dictionary = MergeRuleDictionaries(rulesToMergeDict, item, currentRulesDict, item2);
						foreach (List<PolicyRuleConfig> value in dictionary.Values)
						{
							list.AddRange(value);
						}
					}
					RulesForAssociationOrBinding[key] = new Tuple<int, List<PolicyRuleConfig>>(item, list);
					rulesForScenario = null;
				}
				else
				{
					RulesForAssociationOrBinding.Add(key, rulesToMerge.RulesForAssociationOrBinding[key]);
					rulesForScenario = null;
				}
			}
			ScenariosExempted.UnionWith(rulesToMerge.ScenariosExempted);
		}

		private Dictionary<PolicyScenario, List<PolicyRuleConfig>> MergeRuleDictionaries(Dictionary<PolicyScenario, List<PolicyRuleConfig>> rulesToMergeDict, int rulesToMergeDepth, Dictionary<PolicyScenario, List<PolicyRuleConfig>> currentRulesDict, int currentRulesDepth)
		{
			Dictionary<PolicyScenario, List<PolicyRuleConfig>> dictionary = null;
			Dictionary<PolicyScenario, List<PolicyRuleConfig>> dictionary2 = null;
			if (rulesToMergeDepth < currentRulesDepth)
			{
				dictionary = currentRulesDict;
				dictionary2 = rulesToMergeDict;
			}
			else
			{
				dictionary = rulesToMergeDict;
				dictionary2 = currentRulesDict;
			}
			foreach (PolicyScenario key in dictionary.Keys)
			{
				if (NonOverrideBindingScenarios.Contains(key) || !dictionary2.ContainsKey(key))
				{
					dictionary2[key] = (from rule in dictionary2[key].Union(dictionary[key])
						group rule by new { rule.Identity, rule.PolicyDefinitionConfigId } into rules
						select rules.First()).ToList();
				}
			}
			return dictionary2;
		}
	}

	private const string LoggingClientId = "ComplianceService";

	private readonly ComplianceServiceProvider csp;

	private readonly DarTaskManager darTaskManager;

	private readonly PeriodicPolicyTask darTask;

	private HashSet<PolicyScenario> periodicProcessingScenarios = new HashSet<PolicyScenario> { PolicyScenario.Retention };

	public ComplianceService(PeriodicPolicyTask darTask, DarTaskManager darTaskManager)
	{
		if (darTaskManager == null)
		{
			throw new ArgumentNullException("darTaskManager");
		}
		if (darTask == null)
		{
			throw new ArgumentNullException("darTask");
		}
		csp = darTask.ComplianceServiceProvider;
		this.darTaskManager = darTaskManager;
		this.darTask = darTask;
	}

	public DarTaskExecutionResult ApplyPeriodicPolicies(ComplianceItemContainer root, int periodicProcessingDays)
	{
		if (root == null)
		{
			csp.GetExecutionLog().LogWarnining("ComplianceService", null, null, "Skipping policy processing since root container is null ", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService0.ToString()));
			return DarTaskExecutionResult.Failed;
		}
		using PolicyConfigProvider policyConfigProvider = csp.GetPolicyStore(root);
		if (policyConfigProvider != null)
		{
			PolicyApplicationContext policyApplicationContext = new PolicyApplicationContext();
			policyApplicationContext.Root = root;
			policyApplicationContext.PolicyStore = policyConfigProvider;
			PolicyApplicationContext policyApplicationContext2 = policyApplicationContext;
			return ApplyPolicyInContainer(policyApplicationContext2, root, periodicProcessingDays);
		}
		csp.GetExecutionLog().LogWarnining("ComplianceService", null, null, string.Format(CultureInfo.InvariantCulture, "Skipping policy processing for {0} since Policy Store is null ", new object[1] { root.Id }), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService1.ToString()));
		return DarTaskExecutionResult.Failed;
	}

	private static PolicyApplicationContext GetPolicyApplicationContextForChild(ComplianceItemContainer parent, ComplianceItemContainer child, PolicyApplicationContext parentContext, EffectiveRules parentRules)
	{
		parentContext.ParentRules = null;
		if (child.Ancestors != null && child.Ancestors[0].Id == parent.Id)
		{
			parentContext.ParentRules = parentRules;
		}
		return parentContext;
	}

	private static Dictionary<string, int> GetAncestorContainerIds(ComplianceItemContainer container)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		List<ComplianceItemContainer> ancestors = container.Ancestors;
		int num = 1;
		if (ancestors != null)
		{
			foreach (ComplianceItemContainer item in ancestors)
			{
				dictionary.Add(item.Id, num++);
			}
		}
		return dictionary;
	}

	private static EffectiveRules DetermineEffectiveRules(PolicyApplicationContext policyApplicationContext, IEnumerable<PolicyBindingConfig> bindings, Dictionary<string, int> scopeAncestors)
	{
		EffectiveRules effectiveRules = new EffectiveRules();
		if (bindings != null)
		{
			foreach (PolicyBindingConfig binding in bindings)
			{
				int depth = 0;
				if (binding == null)
				{
					continue;
				}
				if (scopeAncestors != null && scopeAncestors.ContainsKey(binding.Scope.ImmutableIdentity))
				{
					depth = scopeAncestors[binding.Scope.ImmutableIdentity];
				}
				if (binding.IsExempt)
				{
					List<PolicyScenario> exemptedScenarios = GetExemptedScenarios(policyApplicationContext, binding);
					foreach (PolicyScenario item in exemptedScenarios)
					{
						effectiveRules.Exempt(item);
					}
					continue;
				}
				if (binding.PolicyRuleConfigId.HasValue)
				{
					PolicyRuleConfig rule = policyApplicationContext.PolicyStore.FindByIdentity<PolicyRuleConfig>(binding.PolicyRuleConfigId.Value);
					effectiveRules.Add(rule, depth, binding.PolicyAssociationConfigId);
					continue;
				}
				IEnumerable<PolicyRuleConfig> enumerable = policyApplicationContext.PolicyStore.FindByPolicyDefinitionConfigId<PolicyRuleConfig>(binding.PolicyDefinitionConfigId);
				if (enumerable == null)
				{
					continue;
				}
				foreach (PolicyRuleConfig item2 in enumerable)
				{
					effectiveRules.Add(item2, depth, binding.PolicyAssociationConfigId);
				}
			}
		}
		return effectiveRules;
	}

	private static List<PolicyScenario> GetExemptedScenarios(PolicyApplicationContext policyApplicationContext, PolicyBindingConfig binding)
	{
		List<PolicyScenario> list = new List<PolicyScenario>(4);
		PolicyDefinitionConfig policyDefinitionConfig = policyApplicationContext.PolicyStore.FindByIdentity<PolicyDefinitionConfig>(binding.PolicyDefinitionConfigId);
		if (policyDefinitionConfig != null)
		{
			list.Add(policyDefinitionConfig.Scenario);
		}
		else if (binding.PolicyAssociationConfigId.HasValue)
		{
			PolicyAssociationConfig policyAssociationConfig = policyApplicationContext.PolicyStore.FindByIdentity<PolicyAssociationConfig>(binding.PolicyAssociationConfigId.Value);
			if (policyAssociationConfig != null)
			{
				if (policyAssociationConfig.DefaultPolicyDefinitionConfigId.HasValue)
				{
					policyDefinitionConfig = policyApplicationContext.PolicyStore.FindByIdentity<PolicyDefinitionConfig>(policyAssociationConfig.DefaultPolicyDefinitionConfigId.Value);
					if (policyDefinitionConfig != null)
					{
						list.Add(policyDefinitionConfig.Scenario);
					}
				}
				else
				{
					foreach (Guid policyDefinitionConfigId in policyAssociationConfig.PolicyDefinitionConfigIds)
					{
						policyDefinitionConfig = policyApplicationContext.PolicyStore.FindByIdentity<PolicyDefinitionConfig>(policyDefinitionConfigId);
						if (policyDefinitionConfig != null)
						{
							list.Add(policyDefinitionConfig.Scenario);
						}
					}
				}
			}
		}
		return list;
	}

	private static void GetRulesFromBindings(IEnumerable<PolicyBindingConfig> bindings, int depth, PolicyApplicationContext policyApplicationContext, EffectiveRules effectiveRules)
	{
		if (effectiveRules == null)
		{
			throw new ArgumentNullException("effectiveRules");
		}
		if (bindings == null)
		{
			return;
		}
		foreach (PolicyBindingConfig binding in bindings)
		{
			if (binding == null)
			{
				continue;
			}
			if (binding.IsExempt)
			{
				List<PolicyScenario> exemptedScenarios = GetExemptedScenarios(policyApplicationContext, binding);
				foreach (PolicyScenario item in exemptedScenarios)
				{
					effectiveRules.Exempt(item);
				}
				continue;
			}
			if (binding.PolicyRuleConfigId.HasValue)
			{
				PolicyRuleConfig rule = policyApplicationContext.PolicyStore.FindByIdentity<PolicyRuleConfig>(binding.PolicyRuleConfigId.Value);
				effectiveRules.Add(rule, depth, binding.PolicyAssociationConfigId);
				continue;
			}
			IEnumerable<PolicyRuleConfig> enumerable = policyApplicationContext.PolicyStore.FindByPolicyDefinitionConfigId<PolicyRuleConfig>(binding.PolicyDefinitionConfigId);
			if (enumerable == null)
			{
				continue;
			}
			foreach (PolicyRuleConfig item2 in enumerable)
			{
				effectiveRules.Add(item2, depth, binding.PolicyAssociationConfigId);
			}
		}
	}

	private bool ApplyPolicyInEachContainer(PolicyApplicationContext policyApplicationContext, ComplianceItemContainer childContainer, int periodicProcessingDays)
	{
		DarTaskExecutionResult darTaskExecutionResult = ApplyPolicyInContainer(policyApplicationContext, childContainer, periodicProcessingDays);
		return darTaskExecutionResult == DarTaskExecutionResult.Yielded;
	}

	private DarTaskExecutionResult ApplyPolicyInContainer(PolicyApplicationContext policyApplicationContext, ComplianceItemContainer itemContainer, int periodicProcessingDays)
	{
		if (itemContainer != null)
		{
			csp.GetExecutionLog().LogVerbose("ComplianceService", null, null, "ComplianceService: Applying policy for container: " + itemContainer.Id, new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService2.ToString()));
			if (!darTask.ShouldContinue(darTaskManager))
			{
				return DarTaskExecutionResult.Yielded;
			}
			try
			{
				EffectiveRules effectiveRules = GetContainerRules(policyApplicationContext, itemContainer);
				if (itemContainer.SupportsTemplateBinding)
				{
					policyApplicationContext.RulesFromTemplate = effectiveRules;
				}
				if (policyApplicationContext.ParentRules != null)
				{
					effectiveRules.Merge(policyApplicationContext.ParentRules);
				}
				else
				{
					Dictionary<string, int> ancestorContainerIds = GetAncestorContainerIds(itemContainer);
					if (ancestorContainerIds.Keys.Count > 0)
					{
						IEnumerable<PolicyBindingConfig> enumerable = policyApplicationContext.PolicyStore.FindPolicyBindingConfigsByScopes(ancestorContainerIds.Keys);
						if (enumerable != null && enumerable.Count() != 0)
						{
							EffectiveRules rulesToMerge = DetermineEffectiveRules(policyApplicationContext, enumerable, ancestorContainerIds);
							effectiveRules.Merge(rulesToMerge);
						}
					}
					if (policyApplicationContext.RulesFromTemplate != null && !itemContainer.SupportsTemplateBinding)
					{
						effectiveRules.Merge(policyApplicationContext.RulesFromTemplate);
					}
				}
				itemContainer.UpdatePolicy(effectiveRules.RulesForScenario);
				if (itemContainer.HasItems)
				{
					foreach (PolicyScenario periodicProcessingScenario in periodicProcessingScenarios)
					{
						if (itemContainer.SupportsPolicy(periodicProcessingScenario))
						{
							if (effectiveRules.RulesForScenario.ContainsKey(periodicProcessingScenario))
							{
								RunPeriodicRules(itemContainer, periodicProcessingScenario, effectiveRules.RulesForScenario[periodicProcessingScenario]);
							}
						}
						else
						{
							csp.GetExecutionLog().LogVerbose("ComplianceService", null, null, string.Format(CultureInfo.InvariantCulture, "ComplianceService: Not running retention rules for {0} as it does not support retention rules", new object[1] { itemContainer.Id }), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService3.ToString()));
						}
					}
				}
				else if (itemContainer.Level < darTask.MaxLevel)
				{
					if (itemContainer.ShouldProcessPeriodicPolicies(periodicProcessingDays))
					{
						try
						{
							csp.GetExecutionLog().LogVerbose("ComplianceService", null, null, string.Format(CultureInfo.InvariantCulture, "ComplianceService: Applying policy for children of container: {0}. Max Level: {1}; Container Level: {2} ", new object[3] { itemContainer.Id, darTask.MaxLevel, itemContainer.Level }), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService4.ToString()));
							itemContainer.ForEachChildContainer((ComplianceItemContainer childContainer) => ApplyPolicyInEachContainer(GetPolicyApplicationContextForChild(itemContainer, childContainer, policyApplicationContext, effectiveRules), childContainer, periodicProcessingDays), HandlerContainerIterationError);
							itemContainer.SetLastProcessedTime(DateTime.UtcNow);
						}
						catch (Exception exception)
						{
							csp.GetExecutionLog().LogError("ComplianceService", null, null, exception, $"ComplianceService: Error when applying policies for child of {itemContainer.Id}.", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService5.ToString()));
						}
					}
					else
					{
						csp.GetExecutionLog().LogInformation("ComplianceService", null, null, string.Format(CultureInfo.InvariantCulture, "ComplianceService: Skip processing policy for children of container: {0}. Max Level: {1}; Container Level: {2} ", new object[3] { itemContainer.Id, darTask.MaxLevel, itemContainer.Level }), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService14.ToString()));
					}
				}
				else
				{
					csp.GetExecutionLog().LogVerbose("ComplianceService", null, null, string.Format(CultureInfo.InvariantCulture, "ComplianceService: Skipping applying policy for children of container:{0}. Max Level: {1}; Container Level: {2} ", new object[3] { itemContainer.Id, darTask.MaxLevel, itemContainer.Level }), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService12.ToString()));
				}
			}
			catch (CompliancePolicyException exception2)
			{
				csp.GetExecutionLog().LogError("ComplianceService", null, null, exception2, $"ComplianceService: Error when determining and applying policies for {itemContainer.Id}.", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService6.ToString()));
				return DarTaskExecutionResult.Failed;
			}
			return DarTaskExecutionResult.Completed;
		}
		csp.GetExecutionLog().LogWarnining("ComplianceService", null, null, "Skipping policy processing since the container is null ", new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService13.ToString()));
		return DarTaskExecutionResult.Failed;
	}

	private EffectiveRules GetContainerRules(PolicyApplicationContext policyApplicationContext, ComplianceItemContainer itemContainer)
	{
		Dictionary<int, IEnumerable<PolicyBindingConfig>> dictionary = policyApplicationContext.PolicyStore.FindPolicyBindingConfigsByContainer(itemContainer);
		EffectiveRules effectiveRules = new EffectiveRules();
		foreach (int key in dictionary.Keys)
		{
			GetRulesFromBindings(dictionary[key], key, policyApplicationContext, effectiveRules);
		}
		if (itemContainer.SupportsAssociation)
		{
			PolicyAssociationConfig policyAssociationConfig = policyApplicationContext.PolicyStore.FindPolicyAssociationConfigByContainer(itemContainer);
			if (policyAssociationConfig != null && policyAssociationConfig.DefaultPolicyDefinitionConfigId.HasValue)
			{
				PolicyDefinitionConfig policyDefinitionConfig = policyApplicationContext.PolicyStore.FindByIdentity<PolicyDefinitionConfig>(policyAssociationConfig.DefaultPolicyDefinitionConfigId.Value);
				if (policyDefinitionConfig.DefaultPolicyRuleConfigId.HasValue)
				{
					PolicyRuleConfig policyRuleConfig = policyApplicationContext.PolicyStore.FindByIdentity<PolicyRuleConfig>(policyDefinitionConfig.DefaultPolicyRuleConfigId.Value);
					if (policyRuleConfig != null)
					{
						effectiveRules = new EffectiveRules();
						effectiveRules.Add(policyRuleConfig, int.MaxValue, policyAssociationConfig.Identity);
					}
				}
			}
		}
		return effectiveRules;
	}

	private void RunPeriodicRules(ComplianceItemContainer itemContainer, PolicyScenario scenario, List<PolicyRuleConfig> rules)
	{
		if (scenario != PolicyScenario.Retention)
		{
			return;
		}
		foreach (PolicyRuleConfig rule in rules)
		{
			PolicyConfigurationEntry.PolicyRuleWrapper policyRule = GetPolicyRule(rule);
			if (policyRule.Rule != null)
			{
				if (policyRule.LegacyRule != null)
				{
					policyRule.Rule.Mode = RuleMode.Test;
				}
				EvaluateRule(itemContainer, policyRule.Rule, isLegacy: false);
			}
			if (policyRule.LegacyRule != null)
			{
				EvaluateRule(itemContainer, policyRule.LegacyRule, isLegacy: true);
			}
		}
	}

	private void EvaluateRule(ComplianceItemContainer itemContainer, PolicyRule rule, bool isLegacy)
	{
		PolicyEvaluationContext policyEvaluationContext = null;
		try
		{
			ComplianceItemPagedReader pagedReader = csp.GetPagedReader(itemContainer);
			if (!(rule.Condition is QueryPredicate condition))
			{
				string contextData = $"Skipping policy processing for container since QueryPredicate is null. Container Id: {itemContainer.Id} [isLegacyRule={isLegacy}]";
				csp.GetExecutionLog().LogError("ComplianceService", null, null, null, contextData, new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService7.ToString()));
			}
			else
			{
				pagedReader.Condition = condition;
				policyEvaluationContext = PolicyEvaluationContext.Create(pagedReader, Guid.NewGuid().ToString(), csp.GetExecutionLog(), null);
				PolicyEngine.Instance.ExecuteOnPagedReaderApplyActionsOnly(policyEvaluationContext, new List<PolicyRule>(1) { rule });
			}
		}
		catch (CompliancePolicyException exception)
		{
			string contextData2 = $"Compliance Policy Exception when executing policy rules [isLegacyRule={isLegacy}]";
			csp.GetExecutionLog().LogError("ComplianceService", null, null, exception, contextData2, new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService8.ToString()));
		}
		finally
		{
			if (policyEvaluationContext != null && policyEvaluationContext.RulesEvaluationHistory != null)
			{
				string contextData3 = $"Time spent executing policy rules: {policyEvaluationContext.RulesEvaluationHistory.TimeSpent} [isLegacyRule={isLegacy}]";
				csp.GetExecutionLog().LogVerbose("ComplianceService", null, null, contextData3, new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService9.ToString()));
			}
			else
			{
				string contextData4 = $"Rules evaluation history is null [isLegacyRule={isLegacy}]";
				csp.GetExecutionLog().LogError("ComplianceService", null, null, null, contextData4, new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.ComplianceService10.ToString()));
			}
		}
	}

	private PolicyConfigurationEntry.PolicyRuleWrapper GetPolicyRule(PolicyRuleConfig ruleConfig)
	{
		RuleCreatorContext ruleCreatorContext = new RuleCreatorContext(ruleConfig.CreatedBy ?? string.Empty);
		Policy policy = new Policy(ruleConfig.PolicyDefinitionConfigId, new Rule
		{
			RuleXmlBlob = ruleConfig.RuleBlob
		});
		return new PolicyConfigurationEntry.PolicyRuleWrapper((csp.GetRuleCreator() != null) ? csp.GetRuleCreator().ConstructRules(ruleCreatorContext, new Policy[1] { policy }).FirstOrDefault() : null, (csp.GetRuleParser() != null) ? csp.GetRuleParser().GetRule(ruleConfig.RuleBlob) : null);
	}

	private bool HandlerContainerIterationError(ComplianceItemContainer container, Exception exception)
	{
		return false;
	}
}
