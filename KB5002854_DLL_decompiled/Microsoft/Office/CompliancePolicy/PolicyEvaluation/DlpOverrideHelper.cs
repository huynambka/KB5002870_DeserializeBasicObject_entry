using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public static class DlpOverrideHelper
{
	public enum DlpOverrideResult
	{
		None,
		FalsePositiveReported,
		Overridden,
		FalsePositiveReportedAndOverridden
	}

	internal enum DropRuleReasons
	{
		NoEffectiveNotifyUserAction,
		RuleNotAppliedYet,
		RuleAlreadyOverridden
	}

	internal class RuleRestrictivenessComparable : Tuple<PolicyRule, PolicyDefinitionConfig>, IComparable<RuleRestrictivenessComparable>
	{
		private static readonly IList<RuleOverrideOptions> overrideOptionRestrictiveOrder = new RuleOverrideOptions[6]
		{
			RuleOverrideOptions.AllowFalsePositiveOverride,
			RuleOverrideOptions.AllowFalsePositiveOverride | RuleOverrideOptions.AllowOverrideWithoutJustification,
			RuleOverrideOptions.AllowFalsePositiveOverride | RuleOverrideOptions.AllowOverrideWithJustification,
			RuleOverrideOptions.AllowOverrideWithoutJustification,
			RuleOverrideOptions.AllowOverrideWithJustification,
			RuleOverrideOptions.None
		};

		public RuleRestrictivenessComparable(PolicyRule item1, PolicyDefinitionConfig item2)
			: base(item1, item2)
		{
		}

		public int CompareTo(RuleRestrictivenessComparable other)
		{
			int num = 0;
			if (this == other)
			{
				return 0;
			}
			PolicyRule item = base.Item1;
			PolicyRule item2 = other.Item1;
			num = item.CompareRestrictiveActions(item2);
			if (num == 0)
			{
				RuleOverrideOptions ruleOverrideOptions = PolicyUtils.GetRuleOverrideOptions(item);
				RuleOverrideOptions ruleOverrideOptions2 = PolicyUtils.GetRuleOverrideOptions(item2);
				num = overrideOptionRestrictiveOrder.IndexOf(ruleOverrideOptions) - overrideOptionRestrictiveOrder.IndexOf(ruleOverrideOptions2);
			}
			if (num == 0)
			{
				PolicyDefinitionConfig item3 = base.Item2;
				PolicyDefinitionConfig item4 = other.Item2;
				num = ((item3.Priority != item4.Priority) ? (item4.Priority - item3.Priority) : (item2.Priority - item.Priority));
			}
			return num;
		}
	}

	public const int JustificationTextMaxLength = 255;

	public static IList<PolicyConfigurationEntry> LoadPolicyConfigurationsForOverrideWorkflow(PolicyConfigProvider crudMgr, RuleParser ruleParser, RuleCreator ruleCreator, ComplianceItemProperties policyTag, ExecutionLog logger, string itemId, string tenantId)
	{
		return LoadPolicyConfigurationsForOverrideWorkflow(crudMgr, ruleParser, ruleCreator, policyTag, logger, itemId, tenantId, null);
	}

	public static IList<PolicyConfigurationEntry> LoadPolicyConfigurationsForOverrideWorkflow(PolicyConfigProvider crudMgr, RuleParser ruleParser, RuleCreator ruleCreator, ComplianceItemProperties policyTag, ExecutionLog logger, string itemId, string tenantId, IEnumerable<Guid> ruleIds)
	{
		IList<PolicyConfigurationEntry> result = new List<PolicyConfigurationEntry>(0);
		bool flag = ruleIds == null;
		if (flag && (policyTag == null || policyTag.Rules == null || !policyTag.Rules.Any()))
		{
			logger.LogOneEntry("LoadPolicyConfigurationsForOverrideWorkflow", tenantId, string.Empty, ExecutionLog.EventType.Information, "No applied rule", $"Override/ ShowPolicyTip for Item {itemId} of tenant {tenantId} is skipped for all rules because: {DropRuleReasons.RuleNotAppliedYet}", null);
			return result;
		}
		PolicyConfigLoadingHelper.PolicyLoadingResult policyLoadingResult = PolicyConfigLoadingHelper.LoadPolicyConfigurations(crudMgr, PolicyScenario.Dlp, ruleParser, ruleCreator, loadBinding: false);
		if (policyLoadingResult.DetailInfo != PolicyConfigLoadingHelper.PolicyLoadingDetails.Success)
		{
			logger.LogOneEntry("LoadPolicyConfigurationsForOverrideWorkflow", tenantId, string.Empty, ExecutionLog.EventType.Information, "no effective compliance configuration", $"Override/ ShowPolicyTip for Item {itemId} of tenant {tenantId} is skipped because: {policyLoadingResult.DetailInfo}", null);
			return result;
		}
		result = policyLoadingResult.PolicyConfigurations;
		if (ruleIds != null)
		{
			IEnumerable<PolicyConfigurationEntry.PolicyRuleWrapper> source = result.SelectMany((PolicyConfigurationEntry entry) => entry.PolicyRules);
			IList<PolicyConfigurationEntry> list = new List<PolicyConfigurationEntry>(0);
			foreach (Guid ruleId in ruleIds)
			{
				Func<PolicyConfigurationEntry.PolicyRuleWrapper, bool> predicate = (PolicyConfigurationEntry.PolicyRuleWrapper pair) => pair.ActiveRule != null && pair.ActiveRule.ImmutableId == ruleId;
				PolicyConfigurationEntry.PolicyRuleWrapper policyRuleWrapper = source.FirstOrDefault(predicate);
				if (policyRuleWrapper == null || policyRuleWrapper.ActiveRule == null)
				{
					logger.LogOneEntry("LoadPolicyConfigurationsForOverrideWorkflow", tenantId, string.Empty, ExecutionLog.EventType.Information, "drop unqualified rules", $"Override/ ShowPolicyTip for Item {itemId} of tenant {tenantId} is skipped for Rule {ruleId} because: it is not effective", null);
					continue;
				}
				list.Add(new PolicyConfigurationEntry
				{
					PolicyDefinitionConfig = null,
					PolicyRules = new PolicyConfigurationEntry.PolicyRuleWrapper[1] { policyRuleWrapper },
					BindingConfigs = new PolicyBindingConfig[0]
				});
			}
			result = list;
		}
		DropUnQualifiedRules(result, policyTag, itemId, logger, tenantId, flag);
		return result;
	}

	public static IList<PolicyRule> GetMatchedRules(PolicyEvaluationContext context, IList<PolicyConfigurationEntry> policyConfigurations)
	{
		ArgumentValidator.ThrowIfNull("context", context);
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("policyConfigurations", policyConfigurations);
		foreach (PolicyConfigurationEntry policyConfiguration in policyConfigurations)
		{
			RuleMode[] array = policyConfiguration.PolicyRules.Select(delegate(PolicyConfigurationEntry.PolicyRuleWrapper p)
			{
				RuleMode mode = p.ActiveRule.Mode;
				p.ActiveRule.Mode = RuleMode.Test;
				return mode;
			}).ToArray();
			try
			{
				PolicyEngine.Instance.Execute(context, policyConfiguration.PolicyRules.Select((PolicyConfigurationEntry.PolicyRuleWrapper policyRuleWrapper) => policyRuleWrapper.ActiveRule).ToList());
			}
			finally
			{
				for (int num = 0; num < array.Length; num++)
				{
					policyConfiguration.PolicyRules[num].ActiveRule.Mode = array[num];
				}
			}
		}
		Dictionary<Guid, KeyValuePair<PolicyRule, PolicyDefinitionConfig>> ruleTable = new Dictionary<Guid, KeyValuePair<PolicyRule, PolicyDefinitionConfig>>();
		foreach (PolicyConfigurationEntry policyConfiguration2 in policyConfigurations)
		{
			foreach (PolicyConfigurationEntry.PolicyRuleWrapper policyRule in policyConfiguration2.PolicyRules)
			{
				ruleTable.Add(policyRule.ActiveRule.ImmutableId, new KeyValuePair<PolicyRule, PolicyDefinitionConfig>(policyRule.ActiveRule, policyConfiguration2.PolicyDefinitionConfig));
			}
		}
		List<PolicyRule> list = (from p in context.RulesEvaluationHistory.History.ToList().FindAll((RuleEvaluationResult p) => p.IsMatch)
			select ruleTable[p.RuleId].Key).ToList();
		if (!list.Any())
		{
			return new List<PolicyRule>(0);
		}
		List<RuleRestrictivenessComparable> comparableRules = new List<RuleRestrictivenessComparable>(list.Count);
		list.ForEach(delegate(PolicyRule p)
		{
			comparableRules.Add(new RuleRestrictivenessComparable(p, ruleTable[p.ImmutableId].Value));
		});
		PolicyRule item = comparableRules.Max().Item1;
		int num2 = list.IndexOf(item);
		if (num2 > 0)
		{
			PolicyRule value = list[0];
			list[0] = item;
			list[num2] = value;
		}
		return list;
	}

	public static DlpOverrideResult ReportFalsePositiveAndOverride(IList<PolicyRule> matchedRules, ComplianceItem item, ComplianceItemUserAction userAction, string justificationText, string tenantId, ExecutionLog logger, IPolicyParserFactory policyParserFactory)
	{
		return ReportFalsePositiveAndOverride(matchedRules, item, userAction, justificationText, tenantId, logger, policyParserFactory, null, forceApplyUserAction: false);
	}

	public static DlpOverrideResult ReportFalsePositiveAndOverride(IList<PolicyRule> matchedRules, ComplianceItem item, ComplianceItemUserAction userAction, string justificationText, string tenantId, ExecutionLog logger, IPolicyParserFactory policyParserFactory, IPolicyEvaluationReporter reporter)
	{
		return ReportFalsePositiveAndOverride(matchedRules, item, userAction, justificationText, tenantId, logger, policyParserFactory, reporter, forceApplyUserAction: false);
	}

	public static DlpOverrideResult ReportFalsePositiveAndOverride(IList<PolicyRule> matchedRules, ComplianceItem item, ComplianceItemUserAction userAction, string justificationText, string tenantId, ExecutionLog logger, IPolicyParserFactory policyParserFactory, IPolicyEvaluationReporter reporter, bool forceApplyUserAction)
	{
		return ReportFalsePositiveAndOverride(matchedRules, item, userAction, justificationText, tenantId, logger, policyParserFactory, reporter, forceApplyUserAction, new ClassificationRuleStoreImplFactory());
	}

	public static DlpOverrideResult ReportFalsePositiveAndOverride(IList<PolicyRule> matchedRules, ComplianceItem item, ComplianceItemUserAction userAction, string justificationText, string tenantId, ExecutionLog logger, IPolicyParserFactory policyParserFactory, IPolicyEvaluationReporter reporter, bool forceApplyUserAction, IClassificationRuleStoreFactory classificationRuleStoreFactory)
	{
		bool doReportFp = false;
		bool doOverride = false;
		if (forceApplyUserAction)
		{
			ParseUserAction(userAction, out doReportFp, out doOverride);
		}
		else
		{
			PolicyRule rule = matchedRules.First();
			RuleOverrideOptions ruleOverrideOptions = PolicyUtils.GetRuleOverrideOptions(rule);
			if (userAction == ComplianceItemUserAction.Override)
			{
				switch (ruleOverrideOptions)
				{
				case RuleOverrideOptions.None:
					throw new PolicyEvaluationPermanentException("override is not allowed!", null, isPerObjectException: true);
				case RuleOverrideOptions.AllowOverrideWithJustification:
					if (string.IsNullOrWhiteSpace(justificationText))
					{
						throw new PolicyEvaluationPermanentException("justification is required!", null, isPerObjectException: true);
					}
					break;
				}
				doOverride = true;
			}
			else
			{
				doReportFp = true;
				doOverride = (ruleOverrideOptions & RuleOverrideOptions.AllowFalsePositiveOverride) == RuleOverrideOptions.AllowFalsePositiveOverride;
			}
		}
		List<PolicyRule> list = new List<PolicyRule>(0);
		foreach (PolicyRule matchedRule in matchedRules)
		{
			if (doReportFp)
			{
				InternalSetRuleProperty(item, matchedRule.ImmutableId, "falsePositive", "true");
			}
			if (doOverride && matchedRule.IsOverridable)
			{
				InternalSetRuleProperty(item, matchedRule.ImmutableId, "override", "true");
				list.Add(matchedRule);
			}
		}
		doOverride = list.Any();
		PolicyUtils.SaveComplianceItem(item);
		if (doReportFp)
		{
			logger.LogOneEntry("ReportFalsePositiveAndOverride", tenantId, string.Empty, ExecutionLog.EventType.Information, "rules false positive reported together", string.Format("rules false positive reported together for Item '{0}' of tenant '{1}': {2}", item.Id, tenantId, string.Join(",", matchedRules.Select((PolicyRule p) => p.ImmutableId.ToString()))), null);
		}
		if (doOverride)
		{
			logger.LogOneEntry("ReportFalsePositiveAndOverride", tenantId, string.Empty, ExecutionLog.EventType.Information, "rules overridden together", string.Format("rules overridden together for Item '{0}' of tenant '{1}': {2}", item.Id, tenantId, string.Join(",", list.Select((PolicyRule p) => p.ImmutableId.ToString()))), null);
		}
		item.RuleOverrideAction = userAction;
		if (justificationText != null)
		{
			item.RuleOverrideJustificationText = ((justificationText.Length <= 255) ? justificationText : justificationText.Substring(0, 255));
		}
		if (!doOverride && doReportFp && reporter != null)
		{
			PolicyEvaluationContext evaluationContext = BuildEvaluationContext(item, PolicyApplicationMode.ExecuteAction, tenantId, logger, policyParserFactory, null, classificationRuleStoreFactory);
			reporter.EvaluationContext = evaluationContext;
			foreach (PolicyRule matchedRule2 in matchedRules)
			{
				reporter.EvaluationContext.CurrentRule = matchedRule2;
				reporter.LogOneEntry();
			}
		}
		else if (doOverride)
		{
			PolicyEvaluationContext context = BuildEvaluationContext(item, PolicyApplicationMode.UnExecuteAction, tenantId, logger, policyParserFactory, reporter, classificationRuleStoreFactory);
			PolicyEngine.Instance.Execute(context, list);
		}
		return GetDlpOverrideResult(doReportFp, doOverride);
	}

	public static IEnumerable<Guid> GetOverriddenRules(ComplianceItem item)
	{
		ArgumentValidator.ThrowIfNull("item", item);
		IEnumerable<Guid> result = new List<Guid>(0);
		if (item.ComplianceItemProperties == null || item.ComplianceItemProperties.Rules == null || !item.ComplianceItemProperties.Rules.Any())
		{
			return result;
		}
		return from p in item.ComplianceItemProperties.Rules.Values.ToList().FindAll((ComplianceItemRuleInfo p) => p.Properties.ContainsKey("override"))
			select p.RuleId;
	}

	internal static void ParseUserAction(ComplianceItemUserAction userAction, out bool doReportFp, out bool doOverride)
	{
		doReportFp = false;
		doOverride = false;
		switch (userAction)
		{
		case ComplianceItemUserAction.Override:
			doOverride = true;
			break;
		case ComplianceItemUserAction.ReportFalsePositive:
			doReportFp = true;
			break;
		case ComplianceItemUserAction.ReportFalsePositiveAndOverride:
			doReportFp = true;
			doOverride = true;
			break;
		}
	}

	internal static void DropUnQualifiedRules(IList<PolicyConfigurationEntry> policyConfigurations, ComplianceItemProperties policyTag, string itemId, ExecutionLog logger, string tenantId, bool dropNotAppliedRules = true)
	{
		IList<PolicyConfigurationEntry> list = new List<PolicyConfigurationEntry>(0);
		foreach (PolicyConfigurationEntry policyConfiguration in policyConfigurations)
		{
			IList<PolicyConfigurationEntry.PolicyRuleWrapper> list2 = new List<PolicyConfigurationEntry.PolicyRuleWrapper>(0);
			IList<PolicyConfigurationEntry.PolicyRuleWrapper> policyRules = policyConfiguration.PolicyRules;
			foreach (PolicyConfigurationEntry.PolicyRuleWrapper item in policyRules)
			{
				PolicyRule activeRule = item.ActiveRule;
				DropRuleReasons? dropRuleReasons = null;
				if (!PolicyUtils.GetEffectiveActions(activeRule).Any((Action action) => action is NotifyUserAction))
				{
					dropRuleReasons = DropRuleReasons.NoEffectiveNotifyUserAction;
				}
				else if (policyTag != null && policyTag.Rules != null)
				{
					if (!policyTag.Rules.ContainsKey(activeRule.ImmutableId))
					{
						if (dropNotAppliedRules)
						{
							dropRuleReasons = DropRuleReasons.RuleNotAppliedYet;
						}
					}
					else if (policyTag.Rules[activeRule.ImmutableId].Properties != null && policyTag.Rules[activeRule.ImmutableId].Properties.ContainsKey("override"))
					{
						dropRuleReasons = DropRuleReasons.RuleAlreadyOverridden;
					}
				}
				if (dropRuleReasons.HasValue)
				{
					logger.LogOneEntry("DropUnQualifiedRules", tenantId, string.Empty, ExecutionLog.EventType.Information, "drop unqualified rules", $"Override/ ShowPolicyTip for Item {itemId} of tenant {tenantId} is skipped for Rule {activeRule.ImmutableId} because: {dropRuleReasons.Value}", null);
					list2.Add(item);
				}
			}
			if (list2.Count == policyRules.Count)
			{
				list.Add(policyConfiguration);
				continue;
			}
			foreach (PolicyConfigurationEntry.PolicyRuleWrapper item2 in list2)
			{
				policyRules.Remove(item2);
			}
		}
		foreach (PolicyConfigurationEntry item3 in list)
		{
			policyConfigurations.Remove(item3);
		}
	}

	internal static void InternalSetRuleProperty(ComplianceItem item, Guid ruleId, string propertyName, string propertyValue)
	{
		if (item.ComplianceItemProperties == null)
		{
			item.ComplianceItemProperties = new ComplianceItemProperties();
		}
		if (item.ComplianceItemProperties.Rules == null)
		{
			item.ComplianceItemProperties.Rules = new Dictionary<Guid, ComplianceItemRuleInfo>();
		}
		if (!item.ComplianceItemProperties.Rules.ContainsKey(ruleId))
		{
			item.ComplianceItemProperties.Rules.Add(ruleId, new ComplianceItemRuleInfo
			{
				RuleId = ruleId
			});
		}
		if (item.ComplianceItemProperties.Rules[ruleId].Properties == null)
		{
			item.ComplianceItemProperties.Rules[ruleId].Properties = new Dictionary<string, string>();
		}
		item.ComplianceItemProperties.Rules[ruleId].Properties[propertyName] = propertyValue;
		item.ComplianceItemProperties.IsDirty = true;
	}

	private static PolicyEvaluationContext BuildEvaluationContext(ComplianceItem item, PolicyApplicationMode mode, string tenantId, ExecutionLog logger, IPolicyParserFactory policyParserFactory, IPolicyEvaluationReporter reporter, IClassificationRuleStoreFactory classificationRuleStoreFactory)
	{
		PolicyEvaluationContext policyEvaluationContext = PolicyEvaluationContext.Create(item);
		policyEvaluationContext.ApplicationMode = mode;
		policyEvaluationContext.TenantId = tenantId;
		policyEvaluationContext.ExecutionLog = logger;
		policyEvaluationContext.PolicyParserFactory = policyParserFactory;
		if (reporter != null)
		{
			reporter.EvaluationContext = policyEvaluationContext;
			policyEvaluationContext.Auditor = reporter;
		}
		policyEvaluationContext.ClassificationStore = classificationRuleStoreFactory.GetClassificationRuleStore(null);
		return policyEvaluationContext;
	}

	private static DlpOverrideResult GetDlpOverrideResult(bool doReportFalsePositive, bool doOverride)
	{
		if (doReportFalsePositive && doOverride)
		{
			return DlpOverrideResult.FalsePositiveReportedAndOverridden;
		}
		if (doReportFalsePositive)
		{
			return DlpOverrideResult.FalsePositiveReported;
		}
		if (doOverride)
		{
			return DlpOverrideResult.Overridden;
		}
		return DlpOverrideResult.None;
	}
}
