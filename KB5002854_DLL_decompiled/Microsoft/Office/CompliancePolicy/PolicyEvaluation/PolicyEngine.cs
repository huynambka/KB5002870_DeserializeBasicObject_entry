using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class PolicyEngine
{
	private static readonly Guid dlpSPVersionThirteenKillSwitch = new Guid("CF68874C-729E-4D69-821C-3B527BB96291");

	private static readonly Version killSwitchVersion = new Version("1.00.0011.000");

	private static readonly Version realVersion = new Version("1.00.0013.000");

	private static readonly Lazy<PolicyEngine> instance = new Lazy<PolicyEngine>(() => new PolicyEngine(), LazyThreadSafetyMode.PublicationOnly);

	public static Version HighestHonoredVersion
	{
		get
		{
			if (SPKillSwitch.IsActivated(dlpSPVersionThirteenKillSwitch, "5/07/2017", "SPDLP"))
			{
				return killSwitchVersion;
			}
			return realVersion;
		}
	}

	public static PolicyEngine Instance => instance.Value;

	protected PolicyEngine()
	{
	}

	public virtual bool OnRuleError(PolicyEvaluationExceptionBase exception, PolicyEvaluationContext context)
	{
		throw new PolicyEvaluationExceptionBase("An exception was thrown during policy engine execution.", exception, exception.IsPerObjectException);
	}

	public void Execute(PolicyEvaluationContext context, ICollection<PolicyRule> policyRules)
	{
		ExecuteImpl(context, policyRules, shouldEvaluateConditionsPostKql: true);
	}

	public void ExecuteOnPagedReaderApplyActionsOnly(PolicyEvaluationContext context, ICollection<PolicyRule> policyRules)
	{
		ExecuteImpl(context, policyRules, shouldEvaluateConditionsPostKql: false);
	}

	public async Task ExecuteAsync(PolicyEvaluationContext context, ICollection<PolicyRule> policyRules)
	{
		if (context.ComplianceItemPagedReader != null)
		{
			throw new NotSupportedException("Async processing is not supported in paged reader mode!");
		}
		if (context.ApplicationMode == PolicyApplicationMode.UnExecuteRule || context.ApplicationMode == PolicyApplicationMode.UnExecuteRuleWithException)
		{
			throw new NotSupportedException(string.Concat(context.ApplicationMode, " is not supported in paged reader mode!"));
		}
		await ExecuteOnSingleItem(context, policyRules);
	}

	internal static IEnumerable<ComplianceItem> GetNextPageWrapper(PolicyEvaluationContext context)
	{
		try
		{
			return context.ComplianceItemPagedReader.GetNextPage();
		}
		catch (PolicyEvaluationExceptionBase exception)
		{
			if (context.PolicyEvaluationMonitor != null)
			{
				context.PolicyEvaluationMonitor.MarkTaskError(MonitorErrorType.PagedReaderQueryError, exception);
			}
			throw;
		}
	}

	internal static bool IsHostShuttingDown(PolicyEvaluationContext context)
	{
		bool result = false;
		if (context.HostStateProvider != null)
		{
			result = context.HostStateProvider.IsShuttingDown();
		}
		return result;
	}

	internal static TimeSpan CalculateAndLogPolicyApplicationLatency(PolicyEvaluationContext context)
	{
		ComplianceItem sourceItem = context.SourceItem;
		DateTime dateTime = (sourceItem.LastModifiedUtcWhenClassificationLastScanned.Equals(DateTime.MinValue) ? sourceItem.WhenLastModifiedUtc : sourceItem.LastModifiedUtcWhenClassificationLastScanned);
		DateTime dateTime2 = dateTime;
		bool? flag = null;
		if (context.PolicyLastModifiedUtc.HasValue)
		{
			flag = context.PolicyLastModifiedUtc.Value > dateTime;
			if (flag.Value)
			{
				dateTime2 = context.PolicyLastModifiedUtc.Value;
			}
		}
		TimeSpan timeSpan = DateTime.UtcNow - dateTime2;
		if (timeSpan < TimeSpan.Zero)
		{
			timeSpan = TimeSpan.Zero;
		}
		string text = ((context.ComplianceItemPagedReader != null && context.ComplianceItemPagedReader.Scenario.HasValue) ? context.ComplianceItemPagedReader.Scenario.ToString() : string.Empty);
		context.TraceAndLogInformation("Policy application latency on item: {0}. TenantId: {1}. Scenario: {2}. PolicyApplicationMode: {3}. ItemWhenChangedUtc: {4}. PolicyWhenChangedUtc: {5}. ItemId: {6}. TriggeredBy: {7}. Result: {8}. ClassificationLastScannedUtc: {9}. ItemChangedUtcWhenLastScanned: {10}. Rule: {11}. Policy: {12}.", timeSpan, context.TenantId, text, context.ApplicationMode.ToString(), sourceItem.WhenLastModifiedUtc.ToString("o"), context.PolicyLastModifiedUtc.HasValue ? context.PolicyLastModifiedUtc.Value.ToString("o") : string.Empty, sourceItem.Id, (!flag.HasValue) ? "Unknown" : (flag.Value ? "PolicyChange" : "ItemChange"), context.PolicyEvaluationResult.ToString(), sourceItem.ClassificationLastScannedUtc.ToString("o"), sourceItem.LastModifiedUtcWhenClassificationLastScanned.ToString("o"), context.CurrentRule.ImmutableId.ToString("D"), context.CurrentPolicyId.ToString("D"));
		if (context.PolicyEvaluationMonitor != null)
		{
			context.PolicyEvaluationMonitor.PerfCounterProvider.IncrementBy("Average Time Elapsed before Policy Application Happens/item", timeSpan.Ticks, "Average Time Elapsed before Policy Application Happens/item Base");
		}
		return timeSpan;
	}

	internal static IDictionary<string, ComplianceItemActionInfo> GetAppliedActions(ComplianceItem item, Guid ruleId)
	{
		IDictionary<string, ComplianceItemActionInfo> result = new Dictionary<string, ComplianceItemActionInfo>();
		if (item.ComplianceItemProperties != null && item.ComplianceItemProperties.Rules != null && item.ComplianceItemProperties.Rules.TryGetValue(ruleId, out var value) && value.Actions != null)
		{
			result = value.Actions;
		}
		return result;
	}

	internal static bool HasAnyOtherRuleAppliedAction(ComplianceItem item, Guid ruleId, string actionName)
	{
		bool result = false;
		if (item.ComplianceItemProperties != null && item.ComplianceItemProperties.Rules != null)
		{
			foreach (Guid key in item.ComplianceItemProperties.Rules.Keys)
			{
				ComplianceItemRuleInfo complianceItemRuleInfo = item.ComplianceItemProperties.Rules[key];
				if (!(key != ruleId) || complianceItemRuleInfo.Actions == null)
				{
					continue;
				}
				foreach (string key2 in complianceItemRuleInfo.Actions.Keys)
				{
					if (string.Equals(key2, actionName, StringComparison.OrdinalIgnoreCase))
					{
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	internal static void RemoveOverrideTag(ComplianceItem item, Guid ruleId)
	{
		if (item.ComplianceItemProperties != null && item.ComplianceItemProperties.Rules != null && item.ComplianceItemProperties.Rules.TryGetValue(ruleId, out var value) && value.Properties != null && value.Properties.ContainsKey("override"))
		{
			value.Properties.Remove("override");
		}
	}

	internal static void RemoveRuleTag(ComplianceItem item, Guid ruleId)
	{
		if (item.ComplianceItemProperties != null && item.ComplianceItemProperties.Rules != null && item.ComplianceItemProperties.Rules.ContainsKey(ruleId))
		{
			item.ComplianceItemProperties.Rules.Remove(ruleId);
		}
	}

	internal static void AuditWrapper(PolicyEvaluationContext context, System.Action auditableDelegate)
	{
		bool flag = false;
		try
		{
			auditableDelegate();
			flag = true;
		}
		catch (PolicyEvaluationExceptionBase)
		{
			throw;
		}
		finally
		{
			TraceAndLogEvaluationHistoryForItem(context);
			if (context.CurrentRule.Mode != RuleMode.Test)
			{
				bool flag2 = true;
				if (context.Auditor != null)
				{
					flag2 = context.Auditor.LogOneEntry();
					if (flag2)
					{
						TagAuditAction(context);
					}
				}
				if ((context.ApplicationMode == PolicyApplicationMode.UnExecuteRule || context.ApplicationMode == PolicyApplicationMode.UnExecuteRuleWithException) && flag && flag2)
				{
					RemoveRuleTag(context.SourceItem, context.CurrentRule.ImmutableId);
				}
				PolicyUtils.SaveComplianceItem(context.SourceItem);
			}
		}
	}

	internal static void TagAuditAction(PolicyEvaluationContext context)
	{
		ComplianceItem sourceItem = context.SourceItem;
		PolicyRule currentRule = context.CurrentRule;
		ComplianceItemRuleInfo value;
		if (context.ApplicationMode == PolicyApplicationMode.ExecuteAction && PolicyUtils.GetEffectiveActions(currentRule).Any())
		{
			if (sourceItem.ComplianceItemProperties == null)
			{
				sourceItem.ComplianceItemProperties = new ComplianceItemProperties();
			}
			if (sourceItem.ComplianceItemProperties.Rules == null)
			{
				sourceItem.ComplianceItemProperties.Rules = new Dictionary<Guid, ComplianceItemRuleInfo>();
			}
			if (!sourceItem.ComplianceItemProperties.Rules.ContainsKey(currentRule.ImmutableId))
			{
				sourceItem.ComplianceItemProperties.Rules.Add(currentRule.ImmutableId, new ComplianceItemRuleInfo
				{
					RuleId = currentRule.ImmutableId
				});
			}
			if (sourceItem.ComplianceItemProperties.Rules[currentRule.ImmutableId].Actions == null)
			{
				sourceItem.ComplianceItemProperties.Rules[currentRule.ImmutableId].Actions = new Dictionary<string, ComplianceItemActionInfo>();
			}
			sourceItem.ComplianceItemProperties.Rules[currentRule.ImmutableId].Actions["TagReporting"] = new ComplianceItemActionInfo
			{
				ActionName = "TagReporting",
				RuleVersion = Action.DefaultHashCode.ToString(),
				CodeVersion = "1.00.0002.000",
				LastAppliedTimeUTC = DateTime.UtcNow
			};
		}
		else if (sourceItem.ComplianceItemProperties != null && sourceItem.ComplianceItemProperties.Rules != null && sourceItem.ComplianceItemProperties.Rules.TryGetValue(currentRule.ImmutableId, out value) && value.Actions != null && value.Actions.ContainsKey("TagReporting"))
		{
			value.Actions.Remove("TagReporting");
		}
	}

	internal static void TraceAndLogEvaluationHistoryForItem(PolicyEvaluationContext context)
	{
		if ((context.Tracer == null && context.ExecutionLog == null) || context.RulesEvaluationHistory == null)
		{
			return;
		}
		IList<RuleEvaluationResult> history = context.RulesEvaluationHistory.History;
		if (history == null || !history.Any())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Item: ");
		stringBuilder.Append(context.SourceItem.Id);
		stringBuilder.Append("; ");
		foreach (RuleEvaluationResult item in history)
		{
			stringBuilder.Append("RuleId: ");
			stringBuilder.Append(item.RuleId.ToString());
			stringBuilder.Append(";IsMatch: ");
			bool isMatch = item.IsMatch;
			stringBuilder.Append(isMatch.ToString());
			stringBuilder.Append("; ");
			if (!isMatch)
			{
				IList<PredicateEvaluationResult> predicates = item.Predicates;
				if (predicates != null && predicates.Count > 0)
				{
					stringBuilder.Append("Predicates: ");
					foreach (PredicateEvaluationResult item2 in predicates)
					{
						stringBuilder.Append(item2.Type.Name);
						stringBuilder.Append(":");
						stringBuilder.Append(item2.IsMatch.ToString());
						stringBuilder.Append("; ");
					}
					stringBuilder.Append(";");
				}
			}
			IList<ActionExecutionResult> actions = item.Actions;
			if (actions != null && actions.Count > 0)
			{
				stringBuilder.Append("Actions: ");
				foreach (ActionExecutionResult item3 in actions)
				{
					stringBuilder.Append(item3.Type.Name);
					stringBuilder.Append(":");
					stringBuilder.Append(item3.IsExecute.ToString());
					stringBuilder.Append("; ");
				}
				stringBuilder.Append(";");
			}
			if (isMatch)
			{
				continue;
			}
			IList<PropertyEvaluationResult> properties = item.Properties;
			if (properties == null || properties.Count <= 0)
			{
				continue;
			}
			stringBuilder.Append("Properties: ");
			foreach (PropertyEvaluationResult item4 in properties)
			{
				stringBuilder.AppendFormat("Type: '{0}', Name: '{1}'; ", item4.Type.Name, item4.Name);
			}
			stringBuilder.Append(";");
		}
		string contextDataFormat = stringBuilder.ToString();
		context.TraceAndLogInformation(contextDataFormat);
	}

	internal static bool EvaluateCondition(Condition condition, PolicyEvaluationContext context)
	{
		if (condition == null)
		{
			return true;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		bool flag = condition.Evaluate(context);
		stopwatch.Stop();
		RuleEvaluationResult currentRuleResult = context.RulesEvaluationHistory.GetCurrentRuleResult(context);
		currentRuleResult.IsMatch = flag;
		if (context.ComplianceItemPagedReader == null)
		{
			currentRuleResult.Predicates.Add(new PredicateEvaluationResult(condition.GetType(), flag, new List<string>(0), 0, stopwatch.Elapsed));
		}
		return flag;
	}

	internal void ExecuteOnPagedReader(PolicyEvaluationContext context, ICollection<PolicyRule> policyRules, bool shouldEvaluateConditionsPostKql)
	{
		context.TraceAndLogInformation("UpePagedReaderModeStart: Evaluating rule collection on a paged reader under Mode {0}", context.ApplicationMode);
		bool flag = false;
		if (EnterRuleCollection(context) == ExecutionControl.Execute)
		{
			foreach (PolicyRule policyRule in policyRules)
			{
				if (!ShouldEvaluateRule(context, policyRule))
				{
					continue;
				}
				context.TraceAndLogInformation("Evaluating rule '{0}' under Mode {1}", policyRule.ImmutableId, context.ApplicationMode);
				context.CurrentRule = policyRule;
				switch (EnterRule(policyRule, context))
				{
				case ExecutionControl.SkipThis:
					context.TraceAndLogInformation("Skip rule '{0}' after calling EnterRule", policyRule.ImmutableId);
					continue;
				case ExecutionControl.SkipAll:
					context.TraceAndLogInformation("Skip rule collection after calling EnterRule for rule {0}", policyRule.ImmutableId);
					goto end_IL_012d;
				}
				flag = ExecuteOnPagedReader(context, policyRule, shouldEvaluateConditionsPostKql);
				if (ExitRule(policyRule, context) != ExecutionControl.SkipAll && !flag)
				{
					continue;
				}
				context.TraceAndLogInformation("Skip rule collection after calling ExitRule for rule {0}", policyRule.ImmutableId);
				break;
				continue;
				end_IL_012d:
				break;
			}
		}
		context.TraceAndLogInformation("UpePagedReaderModeEnd: Finished rule collection evaluation on a paged reader under Mode {0}", context.ApplicationMode);
		ExitRuleCollection(context);
	}

	internal void ExecuteImpl(PolicyEvaluationContext context, ICollection<PolicyRule> policyRules, bool shouldEvaluateConditionsPostKql)
	{
		if (context.ComplianceItemPagedReader != null)
		{
			ExecuteOnPagedReader(context, policyRules, shouldEvaluateConditionsPostKql);
			return;
		}
		if (context.ApplicationMode == PolicyApplicationMode.UnExecuteRule || context.ApplicationMode == PolicyApplicationMode.UnExecuteRuleWithException)
		{
			throw new NotSupportedException(string.Concat(context.ApplicationMode, " is only supported in paged reader mode!"));
		}
		try
		{
			ExecuteOnSingleItem(context, policyRules).Wait();
		}
		catch (AggregateException ex)
		{
			throw ex.InnerExceptions.First();
		}
	}

	internal bool ExecuteOnPagedReader(PolicyEvaluationContext context, PolicyRule rule, bool shouldEvaluateConditionsPostKql)
	{
		bool result = false;
		context.ComplianceItemPagedReader.Condition = rule.Condition;
		context.TraceAndLogInformation("PagedReader query string for rule '{0}' under Mode {1}: {2}", rule.ImmutableId, context.ApplicationMode, context.ComplianceItemPagedReader.Query);
		IEnumerable<ComplianceItem> nextPageWrapper = GetNextPageWrapper(context);
		int num = 0;
		PolicyScenario? scenario = context.ComplianceItemPagedReader.Scenario;
		while (nextPageWrapper != null)
		{
			int num2 = 0;
			int num3 = 0;
			context.TraceAndLogInformation("In Page {0}, PagedReader for rule '{1}' under Mode {2}", num, rule.ImmutableId, context.ApplicationMode);
			using (IEnumerator<ComplianceItem> enumerator = nextPageWrapper.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ComplianceItem complianceItem = (context.SourceItem = enumerator.Current);
					context.RulesEvaluationHistory.AddRuleEvaluationResult(context);
					context.PolicyEvaluationResult = ItemProcessingResult.Skipped;
					bool flag = false;
					string text = "N/A";
					bool flag2 = false;
					num2++;
					try
					{
						text = context.SourceItem.Id;
						context.SessionCache.Clear();
						if (scenario.HasValue && complianceItem.ShouldSkipPolicyEvaluation(scenario.Value))
						{
							if (context.PolicyEvaluationMonitor != null)
							{
								context.PolicyEvaluationMonitor.MarkItemProcessingSkipped();
							}
							flag = true;
							continue;
						}
						if (context.PolicyEvaluationMonitor != null)
						{
							context.PolicyEvaluationMonitor.MarkItemProcessingStart();
						}
						bool flag3 = ExecuteActionsOnPagedReaderResult(context, rule, shouldEvaluateConditionsPostKql);
						num3++;
						if (context.PolicyEvaluationResult == ItemProcessingResult.PartiallyCompleted && !flag3)
						{
							context.PolicyEvaluationResult = ItemProcessingResult.Completed;
						}
					}
					catch (PolicyEvaluationExceptionBase policyEvaluationExceptionBase)
					{
						if (policyEvaluationExceptionBase is ComplianceItemInitializationException)
						{
							flag2 = true;
						}
						else if (context.PolicyEvaluationResult == ItemProcessingResult.Skipped)
						{
							context.PolicyEvaluationResult = ItemProcessingResult.Failed;
						}
						if (context.PolicyEvaluationMonitor != null)
						{
							context.PolicyEvaluationMonitor.MarkItemProcessingError(policyEvaluationExceptionBase);
						}
						if (policyEvaluationExceptionBase.IsPerObjectException)
						{
							context.TraceAndLogError(policyEvaluationExceptionBase, "Error. Item [Id={0}] is skipped from complete evaluation for Rule {1}.", text, rule.ImmutableId);
							continue;
						}
						throw;
					}
					finally
					{
						if (!flag2 && context.PolicyEvaluationResult != ItemProcessingResult.Skipped)
						{
							CalculateAndLogPolicyApplicationLatency(context);
						}
						if (!flag && context.PolicyEvaluationMonitor != null)
						{
							context.PolicyEvaluationMonitor.MarkItemProcessingEnd();
						}
						context.RulesEvaluationHistory.RemoveRuleEvaluationResult(context);
					}
				}
			}
			context.TraceAndLogInformation("Completed Page {0}. Items read: {1}; Items processed: {2}. PagedReader for rule '{3}' under Mode {4}.", num, num2, num3, rule.ImmutableId, context.ApplicationMode);
			if (num2 == 0)
			{
				context.TraceAndLogInformation("Completed the last page. Stop processing.");
				result = true;
				break;
			}
			if (IsHostShuttingDown(context))
			{
				context.TraceAndLogInformation("Host shutting down. Stop processing.");
				result = true;
				break;
			}
			nextPageWrapper = GetNextPageWrapper(context);
			num++;
		}
		context.SourceItem = null;
		return result;
	}

	internal async Task ExecuteOnSingleItem(PolicyEvaluationContext context, ICollection<PolicyRule> policyRules)
	{
		bool halt = false;
		ComplianceItem item = context.SourceItem;
		context.TraceAndLogInformation("UpeSingleItemModeStart: Evaluating rule collection on a single item {0}", item.Id);
		if (EnterRuleCollection(context) == ExecutionControl.Execute)
		{
			foreach (PolicyRule rule in policyRules)
			{
				if (!ShouldEvaluateRule(context, rule))
				{
					continue;
				}
				context.TraceAndLogInformation("Evaluating rule '{0}' on a single item {1}", rule.ImmutableId, item.Id);
				context.CurrentRule = rule;
				if (context.ComplianceItemPagedReader == null)
				{
					context.RulesEvaluationHistory.AddRuleEvaluationResult(context);
				}
				switch (EnterRule(rule, context))
				{
				case ExecutionControl.SkipThis:
					context.TraceAndLogInformation("Skip rule '{0}' after calling EnterRule for single item {1}", rule.ImmutableId, item.Id);
					continue;
				case ExecutionControl.SkipAll:
					context.TraceAndLogInformation("Skip rule collection after calling EnterRule for rule {0} for single item {1}", rule.ImmutableId, item.Id);
					goto end_IL_0621;
				}
				AuditWrapper(context, delegate
				{
					if (EvaluateCondition(rule.Condition, context))
					{
						if (rule.Mode == RuleMode.Test)
						{
							context.TraceAndLogInformation("Skipping execution of actions '{0}' for rule '{1}' on single item result {2} since rule is in test mode.", string.Join(";", rule.Actions.Select((Action a) => a.Name ?? "<null>")), rule.ImmutableId, item.Id);
						}
						else
						{
							halt = ExecuteActionsOnSingleItem(context, rule);
						}
					}
				});
				if (context.AsyncOperationRequests != null && context.AsyncOperationRequests.Count > 0)
				{
					EnterAsyncOperationBlock(rule, context);
					List<Tuple<Guid, Task<object>>> pendingOperations = context.AsyncOperationRequests.Select((AsyncOperationRequest request) => new Tuple<Guid, Task<object>>(request.Identifier, request.GetTaskFunc(context))).ToList();
					await Task.WhenAll(pendingOperations.Select((Tuple<Guid, Task<object>> op) => op.Item2));
					foreach (Tuple<Guid, Task<object>> pendingOperation in pendingOperations)
					{
						if (pendingOperation.Item2.IsCompleted && !pendingOperation.Item2.IsFaulted)
						{
							context.SessionCache.AddValue(pendingOperation.Item1, await pendingOperation.Item2);
						}
					}
					context.AsyncOperationRequests.Clear();
					ExitAsyncOperationBlock(rule, context);
				}
				if (ExitRule(rule, context) != ExecutionControl.SkipAll && !halt)
				{
					continue;
				}
				context.TraceAndLogInformation("Skip rule collection after calling ExitRule for rule {0} for single item {1}", rule.ImmutableId, item.Id);
				break;
				continue;
				end_IL_0621:
				break;
			}
		}
		context.TraceAndLogInformation("UpeSingleItemModeEnd: Finished rule collection evaluation on a single item {0}", context.SourceItem.Id);
		ExitRuleCollection(context);
	}

	internal bool ExecuteActionsOnPagedReaderResult(PolicyEvaluationContext context, PolicyRule rule, bool shouldEvaluateConditionsPostKql)
	{
		ComplianceItem item = context.SourceItem;
		bool halt = false;
		AuditWrapper(context, delegate
		{
			if (context.ApplicationMode != PolicyApplicationMode.UnExecuteRule && shouldEvaluateConditionsPostKql && rule.Condition != null)
			{
				bool flag = EvaluateCondition(rule.Condition, context);
				context.TraceAndLogInformation("Post-KQL evaluation was {0} for rule '{1}' on paged reader result {2}.", flag ? "a match" : "wasn't a match", rule.ImmutableId, item.Id);
				if ((flag && context.ApplicationMode == PolicyApplicationMode.UnExecuteRuleWithException) || (!flag && context.ApplicationMode == PolicyApplicationMode.ExecuteAction) || (flag && context.ApplicationMode == PolicyApplicationMode.UnExecuteAction))
				{
					context.TraceAndLogInformation("Skipping actions for rule '{0}' on paged reader result {1} running under {2} mode.", rule.ImmutableId, item.Id, context.ApplicationMode);
					return;
				}
			}
			if (rule.Mode == RuleMode.Test)
			{
				context.TraceAndLogInformation("Skipping execution of actions '{0}' for rule '{1}' on paged reader result {2} since rule is in test mode.", string.Join(";", rule.Actions.Select((Action a) => a.Name ?? "<null>")), rule.ImmutableId, item.Id);
			}
			else
			{
				context.TraceAndLogInformation("Execute Actions for rule '{0}' on paged reader result {1}", rule.ImmutableId, item.Id);
				if (EnterRuleActionBlock(rule, context))
				{
					if (context.ApplicationMode == PolicyApplicationMode.ExecuteAction)
					{
						bool flag2 = EnsureRuleTagAndCheckOverride(item, rule.ImmutableId);
						if (flag2 && !rule.IsOverridable)
						{
							RemoveOverrideTag(item, rule.ImmutableId);
							flag2 = false;
						}
						if (!flag2)
						{
							foreach (Action action in rule.Actions)
							{
								bool flag3 = action.ShouldExecute(rule);
								halt = ExecuteAction(action, context, flag3) == ExecutionControl.SkipAll && flag3;
								if (halt)
								{
									context.TraceAndLogInformation("Action '{0}' of Rule {1} halted rules evaluation for paged reader result {2}", action.Name, rule.ImmutableId, item.Id);
									break;
								}
							}
							if (!halt)
							{
								UnExecuteRemovedActions(rule, context);
							}
						}
						else
						{
							context.TraceAndLogInformation("Item {0} is overriden for Rule {1}.  Actions will not be applied.", context.SourceItem.Id, rule.ImmutableId);
						}
					}
					else
					{
						foreach (Action action2 in rule.Actions)
						{
							ExecuteAction(action2, context, isExecute: false);
						}
						UnExecuteRemovedActions(rule, context);
					}
				}
				else
				{
					halt = true;
					context.TraceAndLogInformation("Actions execution for rule '{0}' skipped by EnterRuleActionBlock for paged reader result {1}", rule.ImmutableId, item.Id);
				}
				context.TraceAndLogInformation("Finished execution of Actions for rule '{0}' for paged reader result {1}", rule.ImmutableId, item.Id);
				ExitRuleActionBlock(rule, context);
			}
		});
		return halt;
	}

	internal bool ExecuteActionsOnSingleItem(PolicyEvaluationContext context, PolicyRule rule)
	{
		ComplianceItem sourceItem = context.SourceItem;
		context.TraceAndLogVerbose("Execute Actions for rule '{0}' for single item {1}", rule.ImmutableId, sourceItem.Id);
		bool flag = false;
		if (EnterRuleActionBlock(rule, context))
		{
			foreach (Action action in rule.Actions)
			{
				if (action.ShouldExecute(rule))
				{
					bool flag2 = context.ApplicationMode == PolicyApplicationMode.ExecuteAction;
					flag = ExecuteAction(action, context, flag2) == ExecutionControl.SkipAll;
					if (flag)
					{
						context.TraceAndLogInformation("{0}Executing Action '{1}' of Rule {2} halted rules evaluation for single item {3}", flag2 ? string.Empty : "Un", action.Name, rule.ImmutableId, sourceItem.Id);
						break;
					}
				}
			}
		}
		else
		{
			flag = true;
			context.TraceAndLogInformation("Actions execution for rule '{0}' skipped by EnterRuleActionBlock for single item {1}", rule.ImmutableId, sourceItem.Id);
		}
		context.TraceAndLogVerbose("Finished execution of Actions for rule '{0}' on single item {1} ", rule.ImmutableId, sourceItem.Id);
		ExitRuleActionBlock(rule, context);
		return flag;
	}

	internal void UnExecuteRemovedActions(PolicyRule rule, PolicyEvaluationContext context)
	{
		ComplianceItem sourceItem = context.SourceItem;
		IPolicyParserFactory policyParserFactory = context.PolicyParserFactory;
		if ((policyParserFactory == null || policyParserFactory.GetSupportedActions() == null) && context.TypeRegistration == null)
		{
			context.TraceAndLogInformation("UnExecute removed actions for Rule {0} on item {1} is skipped for because the rule parser is not available", rule.ImmutableId, sourceItem.Id);
			return;
		}
		List<Action> list = new List<Action>(4);
		foreach (KeyValuePair<string, ComplianceItemActionInfo> appliedAction in GetAppliedActions(sourceItem, rule.ImmutableId))
		{
			IList<Action> actions = rule.Actions;
			Func<Action, bool> predicate = delegate(Action p)
			{
				string name = p.Name;
				KeyValuePair<string, ComplianceItemActionInfo> keyValuePair4 = appliedAction;
				return string.Equals(name, keyValuePair4.Key, StringComparison.OrdinalIgnoreCase);
			};
			if (!actions.Any(predicate))
			{
				object[] array = new object[3];
				KeyValuePair<string, ComplianceItemActionInfo> keyValuePair = appliedAction;
				array[0] = keyValuePair.Key;
				array[1] = rule.ImmutableId;
				array[2] = sourceItem.Id;
				context.TraceAndLogInformation("UnExecuting removed Action '{0}' of Rule {1} on item {2}", array);
				KeyValuePair<string, ComplianceItemActionInfo> keyValuePair2 = appliedAction;
				Action action = ActionUtils.CreateAction(context, keyValuePair2.Value);
				if (action != null)
				{
					list.Add(action);
					continue;
				}
				object[] array2 = new object[3];
				KeyValuePair<string, ComplianceItemActionInfo> keyValuePair3 = appliedAction;
				array2[0] = keyValuePair3.Key;
				array2[1] = rule.ImmutableId;
				array2[2] = sourceItem.Id;
				context.TraceAndLogInformation("UnExecute removed action is skipped for {0} of Rule {1} on item {2} because the rule parser does not support this action", array2);
			}
		}
		foreach (Action item in list)
		{
			ExecuteAction(item, context, isExecute: false);
		}
	}

	internal virtual bool ShouldEvaluateRule(PolicyEvaluationContext context, PolicyRule rule)
	{
		if (!rule.IsCompatibleVersion)
		{
			context.TraceAndLogInformation("Rule '{0}' is skipped because of version compatibility. Server version: {1}; Rule version: {2}.", rule.ImmutableId, HighestHonoredVersion, rule.MinimumVersion, rule);
			return false;
		}
		if (!rule.IsSupportedForStage(context.CurrentStage))
		{
			context.TraceAndLogInformation("Rule '{0}' is skipped because its not supported by stage '{1}'. Supported Stages '{2}'", rule.ImmutableId, context.CurrentStage, rule.SupportedStageString);
			return false;
		}
		if (context.ComplianceItemPagedReader == null)
		{
			if (rule.Enabled != RuleState.Enabled)
			{
				context.TraceAndLogInformation("Skip disabled rule '{0}'", rule.ImmutableId);
				return false;
			}
			if (rule.Mode == RuleMode.PendingDeletion)
			{
				context.TraceAndLogInformation("Skip deleted rule '{0}'", rule.ImmutableId);
				return false;
			}
		}
		if (rule.ExpiryDate.HasValue && DateTime.UtcNow > rule.ExpiryDate.Value.ToUniversalTime())
		{
			context.TraceAndLogInformation("Skip rule past expiration date '{0}'", rule.ImmutableId);
			return false;
		}
		if (rule.ActivationDate.HasValue && DateTime.UtcNow < rule.ActivationDate.Value.ToUniversalTime())
		{
			context.TraceAndLogInformation("Skip rule that has not reached activation date '{0}'", rule.ImmutableId);
			return false;
		}
		if (rule.Actions.Count == 0)
		{
			context.TraceAndLogInformation("Skip rule without actions '{0}'", rule.ImmutableId);
			return false;
		}
		return true;
	}

	internal ExecutionControl ExecuteAction(Action action, PolicyEvaluationContext context, bool isExecute)
	{
		context.TraceAndLogInformation("{0}Executing Action '{1}' on item {2}", isExecute ? string.Empty : "Un", action.Name, context.SourceItem.Id);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		ExecutionControl result = ExecutionControl.Execute;
		bool flag = false;
		ComplianceItem sourceItem = context.SourceItem;
		PolicyRule currentRule = context.CurrentRule;
		if (isExecute)
		{
			if (action.IsReExecutable || !GetAppliedActions(sourceItem, currentRule.ImmutableId).ContainsKey(action.Name))
			{
				result = action.Execute(context);
				action.SetActionTag(sourceItem, currentRule, addTag: true);
				flag = true;
			}
		}
		else if (GetAppliedActions(sourceItem, currentRule.ImmutableId).ContainsKey(action.Name))
		{
			if (action.IsUnExecutable && !HasAnyOtherRuleAppliedAction(sourceItem, currentRule.ImmutableId, action.Name))
			{
				result = action.UnExecute(context);
			}
			action.SetActionTag(sourceItem, currentRule, addTag: false);
			flag = true;
		}
		stopwatch.Stop();
		if (flag)
		{
			context.PolicyEvaluationResult = ItemProcessingResult.PartiallyCompleted;
			RuleEvaluationResult currentRuleResult = context.RulesEvaluationHistory.GetCurrentRuleResult(context);
			currentRuleResult.Actions.Add(new ActionExecutionResult(action.GetType(), isExecute, new List<string>(0), 0, stopwatch.Elapsed, action.Name));
			if (context.PolicyEvaluationMonitor != null)
			{
				context.PolicyEvaluationMonitor.MarkActionApplied(isExecute);
			}
		}
		return result;
	}

	protected virtual ExecutionControl EnterRuleCollection(PolicyEvaluationContext context)
	{
		return ExecutionControl.Execute;
	}

	protected virtual ExecutionControl EnterRule(PolicyRule rule, PolicyEvaluationContext context)
	{
		return ExecutionControl.Execute;
	}

	protected virtual ExecutionControl ExitRule(PolicyRule rule, PolicyEvaluationContext context)
	{
		return ExecutionControl.Execute;
	}

	protected virtual bool EnterRuleActionBlock(PolicyRule rule, PolicyEvaluationContext context)
	{
		return true;
	}

	protected virtual void ExitRuleActionBlock(PolicyRule rule, PolicyEvaluationContext context)
	{
	}

	protected virtual void EnterAsyncOperationBlock(PolicyRule rule, PolicyEvaluationContext context)
	{
	}

	protected virtual void ExitAsyncOperationBlock(PolicyRule rule, PolicyEvaluationContext context)
	{
	}

	protected virtual void ExitRuleCollection(PolicyEvaluationContext context)
	{
	}

	private static bool EnsureRuleTagAndCheckOverride(ComplianceItem item, Guid ruleId)
	{
		bool result = false;
		ComplianceItemProperties complianceItemProperties = item.ComplianceItemProperties;
		if (complianceItemProperties == null)
		{
			complianceItemProperties = (item.ComplianceItemProperties = new ComplianceItemProperties());
		}
		if (complianceItemProperties.Rules == null)
		{
			complianceItemProperties.Rules = new Dictionary<Guid, ComplianceItemRuleInfo>();
		}
		if (complianceItemProperties.Rules.ContainsKey(ruleId))
		{
			ComplianceItemRuleInfo complianceItemRuleInfo = complianceItemProperties.Rules[ruleId];
			if (complianceItemRuleInfo.Properties != null && complianceItemRuleInfo.Properties.ContainsKey("override"))
			{
				result = true;
			}
		}
		else
		{
			complianceItemProperties.Rules.Add(ruleId, new ComplianceItemRuleInfo
			{
				RuleId = ruleId
			});
		}
		return result;
	}
}
