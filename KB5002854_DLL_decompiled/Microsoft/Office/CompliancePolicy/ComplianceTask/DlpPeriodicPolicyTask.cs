using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

public class DlpPeriodicPolicyTask : PeriodicPolicyTask
{
	protected internal enum DlpTaskHaltReason
	{
		Unknown,
		ShutdownByTaskManager,
		NoMatchedConfiguredPolicyInPolicyStore,
		NoApplicablePolicyFound,
		NoApplicableRuleFound,
		NoApplicableBindingFound
	}

	protected internal enum SubTaskNames
	{
		LoadPolicyConfigurations,
		ExecuteAction,
		UnExecuteRuleWithException,
		FixOverrideFailure
	}

	private const int DefaultRetryCount = 20;

	private const int DefaultRetryIntervalInSeconds = 300;

	private static readonly string MachineName = "MachineName";

	private static readonly string TaskHaltReason = "TaskHaltReason";

	internal static MemoryCache AccessScopeCache = new MemoryCache("AccessScopeCache", new NameValueCollection { { "cacheMemoryLimitMegabytes", "10" } });

	internal static int AccessScopeCacheDurationInMinutes = 30;

	public override int MaxLevel => 1;

	public override string TaskType => "Common.DLPApplication";

	public IList<Guid> PoliciesScope
	{
		get
		{
			if (ComplianceTaskData.PoliciesScope == null)
			{
				ComplianceTaskData.PoliciesScope = new List<Guid>();
			}
			return ComplianceTaskData.PoliciesScope;
		}
	}

	protected internal ExecutionLog Logger => ComplianceServiceProvider.GetExecutionLog();

	protected internal IPolicyEvaluationReporter Auditor => ComplianceServiceProvider.GetAuditor() as IPolicyEvaluationReporter;

	protected internal RuleParser RuleParser => ComplianceServiceProvider.GetRuleParser();

	protected internal RuleCreator RuleCreator => ComplianceServiceProvider.GetRuleCreator();

	protected internal IWorkloadExtensibility WorkloadExtensibility => ComplianceServiceProvider.GetWorkloadExtensibility();

	protected internal virtual Func<PolicyRule, Condition> CreateConditionForAllActionsAppliedFunc => null;

	protected internal virtual Func<PolicyRule, Condition> CreateConditionForNoActionAppliedFunc => null;

	protected internal virtual Func<PolicyRule, Condition> CreateConditionForIsOverridenFunc => null;

	protected internal virtual Func<PolicyRule, Condition> CreateConditionForRuleAppliedFunc => null;

	protected internal IList<PolicyConfigurationEntry> PolicyConfigurations { get; set; }

	protected internal PolicyApplicationMonitorManager MonitorManager { get; set; }

	protected internal DarPolicyEvaluationHostStateProvider HostStateProvider { get; set; }

	protected internal ComplianceTaskData ComplianceTaskData
	{
		get
		{
			if (base.TaskData == null)
			{
				base.TaskData = new ComplianceTaskData();
			}
			return base.TaskData;
		}
	}

	protected internal virtual IClassificationRuleStoreFactory ClassificationRuleStoreFactory => new ClassificationRuleStoreImplFactory();

	public DlpPeriodicPolicyTask()
	{
		Category = DarTaskCategory.High;
		base.TaskRetryTotalCount = 20;
		base.TaskRetryInterval = new TimeSpan(0, 0, 300);
		PolicyConfigurations = new List<PolicyConfigurationEntry>(4);
		AppendDiagnosticsInfo(MachineName, Environment.MachineName);
	}

	public override DarTaskExecutionResult Execute(DarTaskManager darTaskManager)
	{
		try
		{
			MonitorManager = new PolicyApplicationMonitorManager(MonitorTaskType.DlpPeriodicTask, darTaskManager.ServiceProvider.PerformanceCounter, darTaskManager.ServiceProvider.AlertProvider, base.TenantId, base.Id);
			MonitorManager.MarkTaskStart();
			if (HostStateProvider == null)
			{
				HostStateProvider = new DarPolicyEvaluationHostStateProvider(this, darTaskManager);
			}
			List<Func<bool>> list = new List<Func<bool>>(4);
			list.Add(() => SubTaskWrapper(() => LoadPolicyConfigurations(), SubTaskNames.LoadPolicyConfigurations));
			list.Add(() => SubTaskWrapper(() => UpeTemplateMethod(GenerateConditionForUnExecuteRules, PolicyApplicationMode.UnExecuteRuleWithException), SubTaskNames.UnExecuteRuleWithException));
			List<Func<bool>> list2 = list;
			if (CreateConditionForIsOverridenFunc != null && CreateConditionForNoActionAppliedFunc != null)
			{
				list2.Add(() => SubTaskWrapper(() => UpeTemplateMethod(GenerateConditionForFixOverrideFailures, PolicyApplicationMode.UnExecuteAction), SubTaskNames.FixOverrideFailure));
			}
			list2.Add(() => SubTaskWrapper(() => UpeTemplateMethod(GenerateConditionForExecuteActions, PolicyApplicationMode.ExecuteAction), SubTaskNames.ExecuteAction));
			bool flag = false;
			for (int num = 0; num < list2.Count; num++)
			{
				if (flag)
				{
					break;
				}
				flag = list2[num]();
			}
			DarTaskExecutionResult darTaskExecutionResult = (HostStateProvider.IsShuttingDown() ? DarTaskExecutionResult.Yielded : DarTaskExecutionResult.Completed);
			if (flag && !IsHaltExpected())
			{
				darTaskExecutionResult = DarTaskExecutionResult.Failed;
				string text = $"DlpPeriodicPolicyTask is {darTaskExecutionResult.ToString()}";
				Log("DlpPeriodicPolicyTask", base.TenantId, string.Empty, ExecutionLog.EventType.Information, text, text, null);
			}
			return darTaskExecutionResult;
		}
		finally
		{
			MonitorManager.MarkTaskEnd();
		}
	}

	internal string BuildAndTraceSkipPolicyTaskReasonByPolicyLoading(PolicyConfigLoadingHelper.PolicyLoadingDetails policyLoadDetail)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"DlpPeriodicPolicyTask {SubTaskNames.LoadPolicyConfigurations} for tenant {base.TenantId} is skipped: ");
		if ((policyLoadDetail & PolicyConfigLoadingHelper.PolicyLoadingDetails.NoApplicablePolicyFound) != PolicyConfigLoadingHelper.PolicyLoadingDetails.Success)
		{
			stringBuilder.Append("No effective policy. ");
			TraceTaskHaltReasonToDiagnostics(DlpTaskHaltReason.NoApplicablePolicyFound);
		}
		else if ((policyLoadDetail & PolicyConfigLoadingHelper.PolicyLoadingDetails.NoApplicableRuleFound) != PolicyConfigLoadingHelper.PolicyLoadingDetails.Success)
		{
			stringBuilder.Append("No effective rule. ");
			TraceTaskHaltReasonToDiagnostics(DlpTaskHaltReason.NoApplicableRuleFound);
		}
		else if ((policyLoadDetail & PolicyConfigLoadingHelper.PolicyLoadingDetails.NoApplicableBindingFound) != PolicyConfigLoadingHelper.PolicyLoadingDetails.Success)
		{
			stringBuilder.Append("No effective binding. ");
			TraceTaskHaltReasonToDiagnostics(DlpTaskHaltReason.NoApplicableBindingFound);
		}
		return stringBuilder.ToString();
	}

	internal bool IsHaltExpected()
	{
		if (HostStateProvider.IsShuttingDown() || NoApplicablePolicyRuleBindingLoaded())
		{
			return true;
		}
		return false;
	}

	internal bool IsHostShuttingdownWithTrace()
	{
		if (HostStateProvider.IsShuttingDown())
		{
			TraceTaskHaltReasonToDiagnostics(DlpTaskHaltReason.ShutdownByTaskManager);
			return true;
		}
		return false;
	}

	internal bool IsNoMatchedConfiguredPolicyInPolicyStoreWithTrace()
	{
		if (PolicyConfigurations.Count == 0)
		{
			TraceTaskHaltReasonToDiagnostics(DlpTaskHaltReason.NoMatchedConfiguredPolicyInPolicyStore);
			return true;
		}
		return false;
	}

	internal bool LoadPolicyConfigurations()
	{
		try
		{
			using PolicyConfigProvider crudMgr = ComplianceServiceProvider.GetPolicyStore(base.TenantId);
			PolicyConfigLoadingHelper.PolicyLoadingResult policyLoadingResult = PolicyConfigLoadingHelper.LoadPolicyConfigurations(crudMgr, PolicyScenario.Dlp, RuleParser, RuleCreator);
			if (policyLoadingResult.DetailInfo == PolicyConfigLoadingHelper.PolicyLoadingDetails.Success)
			{
				PolicyConfigurations = policyLoadingResult.PolicyConfigurations;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append($"Dlp periodic policy evaluation for tenant {base.TenantId} begins.");
				if (policyLoadingResult.PartiallySuccessful)
				{
					stringBuilder.Append(" Partial policies were loaded.");
				}
				stringBuilder.Append(" Policies: ");
				foreach (PolicyConfigurationEntry policyConfiguration in PolicyConfigurations)
				{
					PolicyDefinitionConfig policyDefinitionConfig = policyConfiguration.PolicyDefinitionConfig;
					stringBuilder.Append(policyDefinitionConfig.Identity.ToString());
					stringBuilder.Append("; ");
					MonitorManager.PerfCounterProvider.IncrementBy("Dlp Periodic Task Loaded Rule Number", policyConfiguration.PolicyRules.Count);
				}
				if (PoliciesScope != null && PoliciesScope.Count != 0)
				{
					stringBuilder.Append(" Scoped Policies: ");
					stringBuilder.Append(string.Join(",", PoliciesScope));
					ISet<Guid> policiesToScope = new HashSet<Guid>(PoliciesScope);
					PolicyConfigurations = PolicyConfigurations.Where((PolicyConfigurationEntry pc) => policiesToScope.Contains(pc.PolicyDefinitionConfig.Identity)).ToArray();
					if (PolicyConfigurations.Count == 0)
					{
						stringBuilder.Append(". There aren't any policies left to process after scoping.");
					}
				}
				Log(SubTaskNames.LoadPolicyConfigurations.ToString(), base.TenantId, string.Empty, ExecutionLog.EventType.Information, "policy evaluation begins", stringBuilder.ToString(), null);
				MonitorManager.PerfCounterProvider.IncrementBy("Dlp Periodic Task Loaded Policy Number", PolicyConfigurations.Count);
				return IsNoMatchedConfiguredPolicyInPolicyStoreWithTrace() || IsHostShuttingdownWithTrace();
			}
			string contextData = BuildAndTraceSkipPolicyTaskReasonByPolicyLoading(policyLoadingResult.DetailInfo);
			Log(SubTaskNames.LoadPolicyConfigurations.ToString(), base.TenantId, string.Empty, ExecutionLog.EventType.Information, "no effective compliance configuration", contextData, null);
			return true;
		}
		catch (PolicyConfigProviderTransientException ex)
		{
			throw new PolicyEvaluationTransientException(ex.Message, ex, ex.IsPerObjectException);
		}
		catch (PolicyConfigProviderPermanentException ex2)
		{
			throw new PolicyEvaluationPermanentException(ex2.Message, ex2, ex2.IsPerObjectException);
		}
	}

	internal bool NoApplicablePolicyRuleBindingLoaded()
	{
		if (ComplianceTaskData.DiagnosticsInfo.ContainsKey(TaskHaltReason) && (string.Equals(ComplianceTaskData.DiagnosticsInfo[TaskHaltReason], DlpTaskHaltReason.NoApplicablePolicyFound.ToString(), StringComparison.OrdinalIgnoreCase) || string.Equals(ComplianceTaskData.DiagnosticsInfo[TaskHaltReason], DlpTaskHaltReason.NoApplicableRuleFound.ToString(), StringComparison.OrdinalIgnoreCase) || string.Equals(ComplianceTaskData.DiagnosticsInfo[TaskHaltReason], DlpTaskHaltReason.NoApplicableBindingFound.ToString(), StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		return false;
	}

	internal void TraceTaskHaltReasonToDiagnostics(DlpTaskHaltReason haltReason)
	{
		AppendDiagnosticsInfo(TaskHaltReason, haltReason.ToString());
	}

	internal bool UpeTemplateMethod(Func<PolicyRule, Condition> generateConditionFunc, PolicyApplicationMode applicationMode)
	{
		List<PolicyRule> allRules = (from rule in PolicyConfigurations.SelectMany((PolicyConfigurationEntry p) => p.PolicyRules.Select((PolicyConfigurationEntry.PolicyRuleWrapper ruleWrapper) => ruleWrapper.LegacyRule))
			where rule != null
			select rule).ToList();
		List<PolicyRule> allRules2 = (from rule in PolicyConfigurations.SelectMany((PolicyConfigurationEntry p) => p.PolicyRules.Select((PolicyConfigurationEntry.PolicyRuleWrapper ruleWrapper) => ruleWrapper.Rule))
			where rule != null
			select rule).ToList();
		foreach (PolicyConfigurationEntry policyConfiguration in PolicyConfigurations)
		{
			PolicyDefinitionConfig policyDefinitionConfig = policyConfiguration.PolicyDefinitionConfig;
			IList<PolicyConfigurationEntry.PolicyRuleWrapper> policyRules = policyConfiguration.PolicyRules;
			IList<PolicyBindingConfig> bindingConfigs = policyConfiguration.BindingConfigs;
			Log("UpeTemplateMethod", base.TenantId, string.Empty, ExecutionLog.EventType.Information, "Evaluation for Policy Begins", $"UpeTemplateMethod: {applicationMode} begins for Policy {policyDefinitionConfig.Identity}. Rule Count: {policyRules.Count}. Binding Count: {bindingConfigs.Count}", null);
			foreach (PolicyConfigurationEntry.PolicyRuleWrapper item in policyRules)
			{
				if (item.Rule != null)
				{
					if (item.LegacyRule != null)
					{
						item.Rule.Mode = RuleMode.Test;
					}
					if (UpeTemplateMethodExecuteRule(item.Rule, allRules2, bindingConfigs, policyDefinitionConfig, generateConditionFunc, applicationMode, PolicyEngine.Instance.Execute, isNewEngineRule: true))
					{
						return true;
					}
				}
				if (item.LegacyRule != null && UpeTemplateMethodExecuteRule(item.LegacyRule, allRules, bindingConfigs, policyDefinitionConfig, generateConditionFunc, applicationMode, PolicyEngine.Instance.ExecuteOnPagedReaderApplyActionsOnly, isNewEngineRule: false))
				{
					return true;
				}
				MonitorManager.PerfCounterProvider.Increment("Dlp Periodic Task Processed Rule Number");
			}
			MonitorManager.PerfCounterProvider.Increment("Dlp Periodic Task Processed Policy Number");
		}
		return IsHostShuttingdownWithTrace();
	}

	internal Condition GenerateConditionForExecuteActions(PolicyRule rule)
	{
		AndCondition andCondition = new AndCondition();
		andCondition.SubConditions.Add(rule.Condition);
		if (CreateConditionForAllActionsAppliedFunc != null)
		{
			andCondition.SubConditions.Add(new NotCondition(CreateConditionForAllActionsAppliedFunc(rule)));
		}
		if (rule.IsOverridable && CreateConditionForIsOverridenFunc != null)
		{
			andCondition.SubConditions.Add(new NotCondition(CreateConditionForIsOverridenFunc(rule)));
		}
		return andCondition;
	}

	internal Condition GenerateConditionForUnExecuteRules(PolicyRule rule)
	{
		if (KqlHelpers.IsEmptyPredicate(rule.Condition))
		{
			return null;
		}
		AndCondition andCondition = new AndCondition();
		andCondition.SubConditions.Add(new NotCondition(rule.Condition));
		if (CreateConditionForRuleAppliedFunc != null)
		{
			andCondition.SubConditions.Add(CreateConditionForRuleAppliedFunc(rule));
		}
		return andCondition;
	}

	internal Condition GenerateConditionForFixOverrideFailures(PolicyRule rule)
	{
		if (!rule.IsOverridable)
		{
			return null;
		}
		AndCondition andCondition = new AndCondition();
		if (CreateConditionForIsOverridenFunc != null)
		{
			andCondition.SubConditions.Add(CreateConditionForIsOverridenFunc(rule));
		}
		if (CreateConditionForNoActionAppliedFunc != null)
		{
			andCondition.SubConditions.Add(new NotCondition(CreateConditionForNoActionAppliedFunc(rule)));
		}
		return andCondition;
	}

	internal void InternalUpeTemplateMethodWrapper(System.Action action, PolicyApplicationMode applicationMode)
	{
		PolicyEvaluationExceptionBase exception = null;
		try
		{
			GrayException.MapAndReportGrayExceptions(delegate
			{
				try
				{
					action();
				}
				catch (PolicyEvaluationExceptionBase policyEvaluationExceptionBase)
				{
					exception = policyEvaluationExceptionBase;
				}
			});
		}
		catch (GrayException ex)
		{
			exception = new PolicyEvaluationPermanentException(ex.Message, ex, isPerObjectException: false);
		}
		if (exception != null)
		{
			Log("UpeTemplateMethod", base.TenantId, string.Empty, ExecutionLog.EventType.Error, "UpeTemplateMethod error", string.Concat("UpeTemplateMethod ", applicationMode, " Error."), exception);
		}
	}

	internal bool SubTaskWrapper(Func<bool> subtask, SubTaskNames subTaskName)
	{
		PolicyEvaluationExceptionBase exception = null;
		bool halt = false;
		try
		{
			GrayException.MapAndReportGrayExceptions(delegate
			{
				try
				{
					Log(subTaskName.ToString(), base.TenantId, string.Empty, ExecutionLog.EventType.Information, "subTask begins", "DlpPeriodicPolicyTask " + subTaskName.ToString() + " Begins.", null);
					halt = subtask();
					Log(subTaskName.ToString(), base.TenantId, string.Empty, ExecutionLog.EventType.Information, "subTask succeeds", "DlpPeriodicPolicyTask " + subTaskName.ToString() + " succeeds.", null);
				}
				catch (PolicyEvaluationExceptionBase policyEvaluationExceptionBase)
				{
					exception = policyEvaluationExceptionBase;
				}
			});
		}
		catch (GrayException ex)
		{
			exception = new PolicyEvaluationPermanentException(ex.Message, ex, isPerObjectException: false);
		}
		if (exception != null)
		{
			Log(subTaskName.ToString(), base.TenantId, string.Empty, ExecutionLog.EventType.Error, "subTask error", "DlpPeriodicPolicyTask " + subTaskName.ToString() + " Error.", exception);
			if (subTaskName == SubTaskNames.LoadPolicyConfigurations)
			{
				MonitorManager.MarkTaskError(MonitorErrorType.PolicyLoadingError, exception);
			}
			else if (!exception.IsPerObjectException)
			{
				MonitorManager.MarkTaskError(MonitorErrorType.GenericError, exception);
			}
		}
		bool flag = exception != null && exception is PolicyEvaluationPermanentException && !exception.IsPerObjectException;
		if (flag)
		{
			ComplianceTaskData.PermanentErrorMessage = exception.Message;
			ComplianceTaskData.WhenPermanentErrorOccurredUTC = DateTime.UtcNow;
		}
		if (!halt)
		{
			return flag;
		}
		return true;
	}

	internal PolicyEvaluationContext CreatePolicyEvaluationContext(PolicyDefinitionConfig policy, PolicyRule rule, PolicyBindingConfig binding, ComplianceItemPagedReader pagedReader, Condition customizedQueryCondition, PolicyApplicationMode applicationMode, bool isNewEngine, IEnumerable<PolicyBindingConfig> exclusiveBindings = null)
	{
		DateTime? dateTime = ((exclusiveBindings == null || !exclusiveBindings.Any()) ? ((DateTime?)null) : exclusiveBindings.Select((PolicyBindingConfig b) => b.WhenChangedUTC).Max());
		pagedReader.Scenario = policy.Scenario;
		PolicyEvaluationContext policyEvaluationContext = PolicyEvaluationContext.Create(pagedReader);
		policyEvaluationContext.ComplianceItemPagedReader.CustomizedCondition = customizedQueryCondition;
		policyEvaluationContext.CurrentPolicyId = policy.Identity;
		policyEvaluationContext.ApplicationMode = applicationMode;
		policyEvaluationContext.TenantId = base.TenantId;
		policyEvaluationContext.PolicyEvaluationMonitor = MonitorManager;
		policyEvaluationContext.HostStateProvider = HostStateProvider;
		policyEvaluationContext.PolicyLastModifiedUtc = new DateTime?[4] { policy.WhenChangedUTC, rule.WhenChangedUtc, binding.WhenChangedUTC, dateTime }.Max();
		if (Auditor != null)
		{
			policyEvaluationContext.Auditor = Auditor;
			Auditor.EvaluationContext = policyEvaluationContext;
		}
		if (isNewEngine)
		{
			policyEvaluationContext.TypeRegistration = WorkloadExtensibility.TypeRegistration;
			policyEvaluationContext.CreationContext = WorkloadExtensibility.CreationContext;
			policyEvaluationContext.ExecutionLog = WorkloadExtensibility.ExecutionLog;
		}
		else
		{
			policyEvaluationContext.ExecutionLog = Logger;
			policyEvaluationContext.PolicyParserFactory = RuleParser.PolicyParserFactory;
		}
		policyEvaluationContext.ClassificationStore = ClassificationRuleStoreFactory.GetClassificationRuleStore(pagedReader.WorkloadProperties);
		pagedReader.EvaluationContext = policyEvaluationContext;
		return policyEvaluationContext;
	}

	internal void GetExclusiveBindings(PolicyBindingConfig binding, IEnumerable<PolicyBindingConfig> bindings, out IEnumerable<PolicyBindingConfig> exclusiveBindings, out List<ComplianceItemContainer> exclusiveContainers)
	{
		Log("Dlp.GetExclusiveBindings", base.TenantId, string.Empty, ExecutionLog.EventType.Information, "Get Exclusive Bindings Begins", $"Dlp.GetExclusiveBindings: begins for Binding {binding.Scope.ImmutableIdentity}.", null);
		exclusiveContainers = new List<ComplianceItemContainer>();
		exclusiveBindings = new List<PolicyBindingConfig>();
		if (!(binding.Scope.ImmutableIdentity == "All"))
		{
			return;
		}
		exclusiveBindings = bindings.Where((PolicyBindingConfig b) => b.IsExempt && b.Workload == binding.Workload);
		foreach (PolicyBindingConfig exclusiveBinding in exclusiveBindings)
		{
			exclusiveContainers.Add(ComplianceServiceProvider.GetComplianceItemContainer(base.TenantId, exclusiveBinding.Scope, exclusiveBinding.IsExempt));
		}
	}

	protected internal void AppendDiagnosticsInfo(string diagInfoKey, string diagInfoValue)
	{
		if (!string.IsNullOrWhiteSpace(diagInfoKey) && !string.IsNullOrWhiteSpace(diagInfoValue))
		{
			InitializeDiagnosticsInfoIfNeeded();
			if (ComplianceTaskData.DiagnosticsInfo.ContainsKey(diagInfoKey))
			{
				string value = string.Join(";", ComplianceTaskData.DiagnosticsInfo[diagInfoKey], diagInfoValue);
				ComplianceTaskData.DiagnosticsInfo[diagInfoKey] = value;
			}
			else
			{
				ComplianceTaskData.DiagnosticsInfo[diagInfoKey] = diagInfoValue;
			}
		}
	}

	protected virtual ComplianceItemPagedReader GetComplianceItemPagedReader(ComplianceItemContainer container, IEnumerable<ComplianceItemContainer> exclusiveContainers, bool filterResults)
	{
		return ComplianceServiceProvider.GetPagedReader(container, exclusiveContainers, filterResults);
	}

	protected override void AddOrUpdateDiagnosticInfo(DarTaskManager darTaskManager)
	{
		AppendDiagnosticsInfo(MachineName, Environment.MachineName);
		SaveStateToSerializedData(darTaskManager);
	}

	private bool UpeTemplateMethodExecuteRule(PolicyRule rule, List<PolicyRule> allRules, IList<PolicyBindingConfig> bindings, PolicyDefinitionConfig policy, Func<PolicyRule, Condition> generateConditionFunc, PolicyApplicationMode applicationMode, Action<PolicyEvaluationContext, IList<PolicyRule>> engineEvaluationFunc, bool isNewEngineRule)
	{
		Log("UpeTemplateMethod", base.TenantId, string.Empty, ExecutionLog.EventType.Information, "Evaluation for Rule Begins", $"UpeTemplateMethod: {applicationMode} begins for Rule {rule.ImmutableId}.", null);
		Condition condition = generateConditionFunc(rule);
		if (condition == null)
		{
			Log("UpeTemplateMethod", base.TenantId, string.Empty, ExecutionLog.EventType.Information, "Evaluation for Rule is skipped", $"UpeTemplateMethod: {applicationMode} is skipped for Rule {rule.ImmutableId} because the customized rule condition is calculated as null.", null);
			return false;
		}
		foreach (PolicyBindingConfig binding in bindings.Where((PolicyBindingConfig b) => !b.IsExempt && (b.Workload & rule.ApplicableWorkload) == b.Workload))
		{
			Log("UpeTemplateMethod", base.TenantId, string.Empty, ExecutionLog.EventType.Information, "Evaluation for Binding Begins", $"UpeTemplateMethod: {applicationMode} begins for Binding {binding.Scope.ImmutableIdentity}.", null);
			System.Action action = delegate
			{
				using ComplianceItemContainer container = ComplianceServiceProvider.GetComplianceItemContainer(base.TenantId, binding.Scope, binding.IsExempt);
				List<ComplianceItemContainer> exclusiveContainers = null;
				IEnumerable<PolicyBindingConfig> exclusiveBindings = null;
				try
				{
					GetExclusiveBindings(binding, bindings, out exclusiveBindings, out exclusiveContainers);
					using ComplianceItemPagedReader pagedReader = GetComplianceItemPagedReader(container, exclusiveContainers, !isNewEngineRule);
					PolicyEvaluationContext policyEvaluationContext = CreatePolicyEvaluationContext(policy, rule, binding, pagedReader, condition, applicationMode, isNewEngineRule, exclusiveBindings);
					policyEvaluationContext.Rules = allRules;
					engineEvaluationFunc(policyEvaluationContext, new PolicyRule[1] { rule });
				}
				finally
				{
					if (exclusiveContainers != null)
					{
						foreach (ComplianceItemContainer item in exclusiveContainers.Where((ComplianceItemContainer p) => p != null))
						{
							item.Dispose();
						}
					}
				}
			};
			InternalUpeTemplateMethodWrapper(action, applicationMode);
			if (HostStateProvider.IsShuttingDown())
			{
				TraceTaskHaltReasonToDiagnostics(DlpTaskHaltReason.ShutdownByTaskManager);
				return true;
			}
		}
		return false;
	}

	private void InitializeDiagnosticsInfoIfNeeded()
	{
		if (ComplianceTaskData.DiagnosticsInfo == null)
		{
			ComplianceTaskData.DiagnosticsInfo = new Dictionary<string, string>();
		}
	}

	private void Log(string client, string tenantId, string correlationId, ExecutionLog.EventType eventType, string tag, string contextData, Exception exception)
	{
		if (Logger != null)
		{
			Logger.LogOneEntry(client, tenantId, correlationId, eventType, tag, contextData, exception);
		}
	}
}
