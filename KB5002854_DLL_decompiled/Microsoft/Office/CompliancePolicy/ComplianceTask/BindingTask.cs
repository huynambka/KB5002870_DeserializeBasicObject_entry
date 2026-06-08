using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.PolicySync;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

public class BindingTask : ComplianceTask<BindingTask.StoredBindings>
{
	private delegate bool ProcessPolicyDelegate(ComplianceItemContainer complianceItemContainer, StoredBinding storedBinding, PolicyConfigProvider policyConfigProvider, DarTaskManager dartaskManager, out bool yielded, ref bool byForceRetry);

	[DataContract]
	public class StoredBinding
	{
		[DataMember]
		public Guid DefinitionId { get; set; }

		[DataMember]
		public Guid DefinitionVersion { get; set; }

		[DataMember]
		public Guid RuleId { get; set; }

		[DataMember]
		public Guid RuleVersion { get; set; }

		[DataMember]
		public Guid BindingId { get; set; }

		[DataMember]
		public Guid BindingVersion { get; set; }

		[DataMember]
		public string Scope { get; set; }

		[DataMember]
		public string DisplayName { get; set; }

		[DataMember]
		public string Name { get; set; }

		[DataMember]
		public PolicyScenario Scenario { get; set; }

		[DataMember]
		public Workload Workload { get; set; }

		[DataMember]
		public PolicyBindingTypes BindingType { get; set; }

		[DataMember]
		public string RuleBlob { get; set; }

		[DataMember]
		public DateTime? PolicyLastModifiedUtc { get; set; }

		[DataMember]
		public bool IsExempt { get; set; }

		public StoredBinding(Guid definitionId, Guid definitionVersion, Guid ruleId, Guid ruleVersion, Guid bindingId, Guid bindingVersion, string scope, string displayName, string name, PolicyScenario scenario, Workload workload, PolicyBindingTypes bindingType, string ruleBlob, DateTime? policyLastModifiedUtc, bool isExempt)
		{
			DefinitionId = definitionId;
			DefinitionVersion = definitionVersion;
			RuleId = ruleId;
			RuleVersion = ruleVersion;
			BindingId = bindingId;
			BindingVersion = bindingVersion;
			Scope = scope;
			DisplayName = displayName;
			Name = name;
			Scenario = scenario;
			Workload = workload;
			BindingType = bindingType;
			RuleBlob = ruleBlob;
			PolicyLastModifiedUtc = policyLastModifiedUtc;
			IsExempt = isExempt;
		}
	}

	[DataContract]
	public class StoredBindings : ComplianceTaskData
	{
		private List<StoredBinding> bindingsToAdd;

		private List<StoredBinding> bindingsToRemove;

		private Dictionary<Guid, UnifiedPolicyStatus> completedBindings;

		[DataMember]
		public List<StoredBinding> BindingsToAdd => bindingsToAdd;

		[DataMember]
		public List<StoredBinding> BindingsToRemove => bindingsToRemove;

		[DataMember]
		public UnifiedPolicyStatus TriggerObjectStatus { get; set; }

		[DataMember]
		public Dictionary<Guid, UnifiedPolicyStatus> CompletedBindings => completedBindings;

		[DataMember]
		public string WorkloadData { get; set; }

		[DataMember]
		public int SkippedDueToRetryNeed { get; set; }

		[DataMember]
		public string StatusPublishingError { get; set; }

		public StoredBindings()
		{
			Init(default(StreamingContext));
		}

		[OnDeserializing]
		private void Init(StreamingContext ctx)
		{
			bindingsToAdd = new List<StoredBinding>(4);
			bindingsToRemove = new List<StoredBinding>(4);
			completedBindings = new Dictionary<Guid, UnifiedPolicyStatus>();
		}
	}

	[DataContract]
	public class BindingError
	{
		[DataMember]
		public string ContainerId { get; set; }

		[DataMember]
		public string ErrorMessage { get; set; }

		[DataMember]
		public UnifiedPolicyErrorCode ErrorCode { get; set; }

		[DataMember]
		public bool ShouldRetry { get; set; }

		public BindingError(string containerId, string errMessage, UnifiedPolicyErrorCode errorCode, bool shouldRetry)
		{
			ContainerId = containerId;
			ErrorMessage = errMessage;
			ErrorCode = errorCode;
			ShouldRetry = shouldRetry;
		}
	}

	private const string PolicyContainerDoesNotExist = "Policy container does not exist";

	private const string LoggingClientId = "BindingTask";

	private const int DefaultRetryCount = 5;

	private const int DefaultRetryIntervalInSeconds = 135;

	private const int DefaultMaxNumberOfErrors = 100;

	public override string TaskType => "Common.BindingApplication";

	public override string WorkloadData
	{
		get
		{
			return Bindings.WorkloadData;
		}
		set
		{
			Bindings.WorkloadData = value;
		}
	}

	public override string CorrelationId
	{
		get
		{
			if (Bindings.TriggerObjectStatus != null && Bindings.TriggerObjectStatus.Version != null)
			{
				return Bindings.TriggerObjectStatus.Version.InternalStorage.ToString();
			}
			return base.CorrelationId;
		}
	}

	public StoredBindings Bindings
	{
		get
		{
			if (base.TaskData == null)
			{
				base.TaskData = new StoredBindings();
			}
			return base.TaskData;
		}
	}

	public override TimeSpan DefaultMaxRunningTimeThreshold => TimeSpan.FromMinutes(9.0);

	internal Workload Workload { get; set; }

	internal PolicyScenario? BindingScenario { get; set; }

	internal bool ShouldLogReliabilityMetrics { get; private set; }

	internal DiagnosticsMonitoringStatusCache MonitoringStatusCache { get; set; }

	protected internal PolicyApplicationMonitorManager MonitorManager { get; set; }

	protected internal virtual TimeSpan QueryBasedBindingUnApplicationRetryInterval => TimeSpan.FromMinutes(30.0);

	public BindingTask()
	{
		Category = DarTaskCategory.Urgent;
		base.TaskRetryTotalCount = 5;
		base.TaskRetryInterval = new TimeSpan(0, 0, 135);
	}

	public void InsertBindingToAdd(PolicyDefinitionConfig definition, PolicyRuleConfig rule, PolicyBindingConfig binding)
	{
		InsertBinding(Bindings.BindingsToAdd, definition, rule, binding);
	}

	public void InsertBindingToRemove(PolicyDefinitionConfig definition, PolicyRuleConfig rule, PolicyBindingConfig binding, PolicyRuleConfig originalRuleBeforeDelete)
	{
		InsertBinding(Bindings.BindingsToRemove, definition, rule, binding, originalRuleBeforeDelete);
	}

	public void SetTriggerObject(PolicyConfigBase configObject, Guid? policyId, ConfigurationObjectType type, Mode mode)
	{
		if (Bindings.TriggerObjectStatus == null)
		{
			UnifiedPolicyStatus policyStatusFromPolicyConfig = GetPolicyStatusFromPolicyConfig(configObject, policyId, type, mode);
			Bindings.TriggerObjectStatus = policyStatusFromPolicyConfig;
			return;
		}
		throw new CompliancePolicyException("Cannot set the trigger object after status has already created");
	}

	public void AddCompletedBinding(PolicyBindingConfig binding, Guid? policyId)
	{
		UnifiedPolicyStatus policyStatusFromPolicyConfig = GetPolicyStatusFromPolicyConfig(binding, policyId, ConfigurationObjectType.Scope, binding.Mode);
		Bindings.CompletedBindings[binding.Identity] = policyStatusFromPolicyConfig;
	}

	public IEnumerable<UnifiedPolicyStatus> GetCompletedBindings()
	{
		return Bindings.CompletedBindings.Values.Concat(new UnifiedPolicyStatus[1] { Bindings.TriggerObjectStatus });
	}

	public override DarTaskExecutionResult Execute(DarTaskManager darTaskManager)
	{
		Initialize(darTaskManager);
		DarTaskExecutionResult darTaskExecutionResult = DarTaskExecutionResult.Yielded;
		int num = Bindings.BindingsToAdd.Count + Bindings.BindingsToRemove.Count;
		int num2 = num;
		Exception defaultException = null;
		PolicyConfigProvider policyConfigProvider = null;
		try
		{
			if (MonitorManager != null)
			{
				MonitorManager.MarkTaskStart();
			}
			Log(darTaskManager, "Binding task executing", DarExecutionLogClientIDs.BindingTask0);
			if (Bindings.SkippedDueToRetryNeed >= num)
			{
				Bindings.SkippedDueToRetryNeed = 0;
			}
			int skippedDueToNeedToRetry = Bindings.SkippedDueToRetryNeed;
			bool byForceRetry = false;
			bool yielded = false;
			policyConfigProvider = ComplianceServiceProvider.GetPolicyStore(base.TenantId);
			InitializeMonitoringStatusCache(darTaskManager, policyConfigProvider);
			if (ForEachBindings(Bindings.BindingsToRemove, RemoveBinding, darTaskManager, policyConfigProvider, ref skippedDueToNeedToRetry, ref byForceRetry, ref yielded))
			{
				ForEachBindings(Bindings.BindingsToAdd, AddBinding, darTaskManager, policyConfigProvider, ref skippedDueToNeedToRetry, ref byForceRetry, ref yielded);
			}
			num2 = Bindings.BindingsToAdd.Count + Bindings.BindingsToRemove.Count;
			if (num2 == 0 || (!yielded && byForceRetry))
			{
				darTaskExecutionResult = (Bindings.CompletedBindings.Values.Any((UnifiedPolicyStatus status) => status.ErrorCode != UnifiedPolicyErrorCode.Success) ? DarTaskExecutionResult.Failed : DarTaskExecutionResult.Completed);
			}
			else if (skippedDueToNeedToRetry > Bindings.SkippedDueToRetryNeed)
			{
				Bindings.SkippedDueToRetryNeed = skippedDueToNeedToRetry;
				darTaskExecutionResult = DarTaskExecutionResult.TransientError;
			}
			else
			{
				darTaskExecutionResult = DarTaskExecutionResult.Yielded;
			}
			DarTaskExecutionResult darTaskExecutionResult2 = BindingTaskWorkloadDataManager.UpdateWorkloadData(this, darTaskExecutionResult, QueryBasedBindingUnApplicationRetryInterval);
			LogReliabilityMonitorResult(darTaskManager, string.Format(CultureInfo.InvariantCulture, "Binding task execution finished. ExecutionResult:{0}", new object[1] { darTaskExecutionResult2.ToString() }), darTaskExecutionResult2);
			return darTaskExecutionResult2;
		}
		catch (Exception ex)
		{
			defaultException = ex;
			LogReliabilityMonitorResult(darTaskManager, string.Format(CultureInfo.InvariantCulture, "Binding task failed with exception. ExceptionType:{0}", new object[1] { ex.GetType() }), null, ex);
			throw;
		}
		finally
		{
			if (MonitoringStatusCache != null)
			{
				MonitoringStatusCache.PublishStatus(defaultException);
			}
			policyConfigProvider?.Dispose();
			Log(darTaskManager, $"Binding task exited with result {darTaskExecutionResult}, Processed {num - num2}/{num}, Need retry: {Bindings.SkippedDueToRetryNeed}", DarExecutionLogClientIDs.BindingTask1);
			if (MonitorManager != null)
			{
				MonitorManager.MarkTaskEnd();
			}
			LogReliabilityMonitorEnd(darTaskManager, "Exit reliability monitor.");
		}
	}

	public override void CompleteTask(DarTaskManager darTaskManager)
	{
		try
		{
			PublishStatus();
		}
		catch (PolicyConfigProviderPermanentException ex)
		{
			Bindings.StatusPublishingError = "PolicyConfigProviderPermanentException occured: " + ex.Message;
			LogError(darTaskManager, ex, "Binding task failed during status publishing", DarExecutionLogClientIDs.BindingTask14);
			throw;
		}
	}

	internal static bool IsDarBasedDlp(PolicyScenario scenario, Workload workload)
	{
		if (scenario == PolicyScenario.Dlp)
		{
			if (!workload.HasFlag(Workload.SharePoint) && !workload.HasFlag(Workload.OneDriveForBusiness))
			{
				return workload.HasFlag(Workload.SharePointOnPremises);
			}
			return true;
		}
		return false;
	}

	internal void Initialize(DarTaskManager darTaskManager)
	{
		InitializeReliabilityMonitor(darTaskManager);
		PopulateBindingInfo();
		ConstructMonitor(darTaskManager);
	}

	internal void PopulateBindingInfo()
	{
		Workload = Bindings.TriggerObjectStatus.Workload;
		BindingScenario = null;
		StoredBinding storedBinding = Bindings.BindingsToRemove.FirstOrDefault();
		if (storedBinding == null)
		{
			storedBinding = Bindings.BindingsToAdd.FirstOrDefault();
		}
		if (storedBinding != null)
		{
			BindingScenario = storedBinding.Scenario;
		}
	}

	internal void ConstructMonitor(DarTaskManager darTaskManager)
	{
		if (BindingScenario.HasValue)
		{
			MonitorTaskType? monitorTaskType = null;
			PolicyScenario value = BindingScenario.Value;
			if (value == PolicyScenario.Dlp && IsQueryBasedBindingUnApplicationScenario())
			{
				monitorTaskType = MonitorTaskType.DlpSyncUpdateTask;
			}
			if (monitorTaskType.HasValue)
			{
				MonitorManager = new PolicyApplicationMonitorManager(monitorTaskType.Value, darTaskManager.ServiceProvider.PerformanceCounter, darTaskManager.ServiceProvider.AlertProvider, base.TenantId, base.Id);
			}
		}
	}

	internal void InitializeReliabilityMonitor(DarTaskManager darTaskManager)
	{
		ShouldLogReliabilityMetrics = false;
		if (BindingScenario.HasValue)
		{
			PolicyScenario value = BindingScenario.Value;
			if (value == PolicyScenario.Dlp && (Workload.HasFlag(Workload.SharePoint) || Workload.HasFlag(Workload.OneDriveForBusiness) || Workload.HasFlag(Workload.SharePointOnPremises)))
			{
				ShouldLogReliabilityMetrics = true;
				LogReliabilityMonitorStart(darTaskManager, "Binding application task started.");
			}
		}
	}

	internal bool IsQueryBasedBindingUnApplicationScenario()
	{
		if (!BindingScenario.HasValue)
		{
			return false;
		}
		PolicyScenario value = BindingScenario.Value;
		if (value == PolicyScenario.Dlp && (Workload.HasFlag(Workload.SharePoint) || Workload.HasFlag(Workload.OneDriveForBusiness) || Workload.HasFlag(Workload.SharePointOnPremises)))
		{
			if (!Bindings.BindingsToRemove.Any((StoredBinding p) => !p.IsExempt))
			{
				return Bindings.BindingsToAdd.Any((StoredBinding p) => p.IsExempt);
			}
			return true;
		}
		return false;
	}

	internal void UpdateMonitoringStatusCache(StoredBinding storedBinding, UnifiedPolicyMonitoringStage stage, string status)
	{
		UpdateMonitoringStatusCache(storedBinding, stage, status, null);
	}

	internal void UpdateMonitoringStatusCache(StoredBinding storedBinding, UnifiedPolicyMonitoringStage stage, string status, string errorMessage)
	{
		if (MonitoringStatusCache != null)
		{
			string message = null;
			switch (status)
			{
			case "Started":
				message = DiagnosticsMonitoringConstants.MonitoringMessages.GetApplyingStartedMessage(storedBinding.RuleId, storedBinding.RuleVersion, storedBinding.BindingId, storedBinding.BindingVersion);
				break;
			case "Postponed":
				message = DiagnosticsMonitoringConstants.MonitoringMessages.GetApplyingPostponedMessage(storedBinding.RuleId, storedBinding.RuleVersion, storedBinding.BindingId, storedBinding.BindingVersion);
				break;
			case "Success":
				message = DiagnosticsMonitoringConstants.MonitoringMessages.GetAppliedSuccessMessage(storedBinding.RuleId, storedBinding.RuleVersion, storedBinding.BindingId, storedBinding.BindingVersion);
				break;
			case "Error":
				message = DiagnosticsMonitoringConstants.MonitoringMessages.GetAppliedErrorMessage(storedBinding.RuleId, storedBinding.RuleVersion, storedBinding.BindingId, storedBinding.BindingVersion, errorMessage);
				break;
			}
			MonitoringStatusCache.UpdateCache(storedBinding.RuleId, ConfigurationObjectType.Rule, storedBinding.RuleVersion, storedBinding.Workload, stage, status, message);
		}
	}

	internal void InitializeMonitoringStatusCache(DarTaskManager darTaskManager, PolicyConfigProvider pcp)
	{
		TenantContext tenantContext = ComplianceServiceProvider.TryGetMsoTenantContext(base.TenantId);
		if (tenantContext == null)
		{
			return;
		}
		IPolicySyncWebserviceClient svcClient = darTaskManager.ServiceProvider.TryGetSyncSvcClient(tenantContext);
		if (svcClient != null)
		{
			MonitoringStatusCache = new DiagnosticsMonitoringStatusCache(tenantContext.TenantId, darTaskManager.ServiceProvider.ExecutionLog.GetDarCorrelationId(this), delegate(IEnumerable<PublishMonitoringStatus> statuses)
			{
				pcp.PublishMonitoringStatus(statuses, svcClient, darTaskManager.ServiceProvider.GetPartnerName());
			});
		}
	}

	protected internal virtual bool ChangeAffectsWorkload(PolicyDefinitionConfig definition, ChangeType changeType, PolicyConfigProvider provider)
	{
		if (definition.Scenario == PolicyScenario.Hold || definition.Scenario == PolicyScenario.CaseHold)
		{
			if (definition.IsModified(PolicyDefinitionConfigSchema.Enabled) || definition.IsModified(PolicyDefinitionConfigSchema.Mode) || changeType == ChangeType.Delete)
			{
				return true;
			}
		}
		else if (IsDarBasedDlp(definition.Scenario, definition.Workload) && ((definition.IsModified(PolicyDefinitionConfigSchema.Mode) && definition.Mode == Mode.PendingDeletion) || (definition.IsModified(PolicyDefinitionConfigSchema.Enabled) && !definition.Enabled)))
		{
			return true;
		}
		return false;
	}

	protected internal virtual bool ChangeAffectsWorkload(PolicyRuleConfig rule, ChangeType changeType, PolicyConfigProvider provider, PolicyRuleConfig originalRule, out PolicyDefinitionConfig policy)
	{
		policy = null;
		if (rule.Scenario == PolicyScenario.Hold || rule.Scenario == PolicyScenario.CaseHold)
		{
			if (rule.IsModified(PolicyRuleConfigSchema.Enabled) || rule.IsModified(PolicyRuleConfigSchema.RuleBlob) || rule.IsModified(PolicyRuleConfigSchema.Mode) || changeType == ChangeType.Delete || Utility.IsWorkloadChanged(rule, originalRule))
			{
				policy = provider.FindByIdentity<PolicyDefinitionConfig>(rule.PolicyDefinitionConfigId);
				if (policy != null)
				{
					return true;
				}
			}
		}
		else if (IsDarBasedDlp(rule.Scenario, rule.Workload) && ((rule.IsModified(PolicyRuleConfigSchema.Mode) && rule.Mode == Mode.PendingDeletion) || (rule.IsModified(PolicyRuleConfigSchema.Enabled) && !rule.Enabled) || Utility.AnyWorkloadRemoved(rule, originalRule)))
		{
			policy = provider.FindByIdentity<PolicyDefinitionConfig>(rule.PolicyDefinitionConfigId);
			if (policy != null)
			{
				return true;
			}
		}
		return false;
	}

	protected internal virtual bool ChangeAffectsWorkload(PolicyBindingConfig binding, ChangeType changeType, PolicyConfigProvider provider, out PolicyDefinitionConfig policy)
	{
		policy = provider.FindByIdentity<PolicyDefinitionConfig>(binding.PolicyDefinitionConfigId);
		if (policy != null && IsDarBasedDlp(policy.Scenario, binding.Workload))
		{
			if (binding.IsModified(PolicyBindingConfigSchema.Mode))
			{
				return binding.Mode == Mode.PendingDeletion;
			}
			return false;
		}
		return false;
	}

	protected internal virtual bool ChangeAffectsWorkload(PolicyBindingSetConfig binding, ChangeType changeType, PolicyConfigProvider provider, out PolicyDefinitionConfig definition)
	{
		definition = provider.FindByIdentity<PolicyDefinitionConfig>(binding.PolicyDefinitionConfigId);
		if ((binding.IsModified(PolicyBindingSetConfigSchema.AppliedScopes) || changeType == ChangeType.Delete) && definition != null && (definition.Scenario == PolicyScenario.Hold || definition.Scenario == PolicyScenario.Dlp || definition.Scenario == PolicyScenario.CaseHold))
		{
			return true;
		}
		return false;
	}

	private bool AddContainerBinding(ComplianceItemContainer container, StoredBinding storedBinding, PolicyConfigProvider pcp, DarTaskManager darTaskManager, PolicyDefinitionConfig definition, PolicyRuleConfig rule, ref List<BindingError> bindingTransientErrors, ref List<BindingError> bindingPermanentErrors)
	{
		UpdateMonitoringStatusCache(storedBinding, UnifiedPolicyMonitoringStage.Applying, "Started");
		bool flag = false;
		if (bindingTransientErrors.Count + bindingTransientErrors.Count < 100)
		{
			string text = string.Empty;
			if (container != null && container.SupportsBinding(storedBinding.Workload, storedBinding.Scope))
			{
				bool shouldRetry = false;
				UnifiedPolicyErrorCode unifiedPolicyErrorCode = UnifiedPolicyErrorCode.Success;
				if ((storedBinding.RuleVersion == Guid.Empty || (rule.Version != null && rule.Version.CompareTo(PolicyVersion.Create(storedBinding.RuleVersion)) >= 0)) && (storedBinding.DefinitionVersion == Guid.Empty || (definition.Version != null && definition.Version.CompareTo(PolicyVersion.Create(storedBinding.DefinitionVersion)) >= 0)))
				{
					try
					{
						if (!definition.Enabled || definition.Mode != Mode.Enforce || !rule.Enabled || rule.Mode != Mode.Enforce)
						{
							Log(darTaskManager, $"Skip policy application because either policy or rule is not active. Scope: {storedBinding.Scope}. DisplayName: {storedBinding.DisplayName}. definition: {definition.Enabled}:{definition.Mode}, rule: {rule.Enabled}:{rule.Mode}", DarExecutionLogClientIDs.BindingTask1);
							UpdateMonitoringStatusCache(storedBinding, UnifiedPolicyMonitoringStage.Applied, "Success");
							return false;
						}
						PolicyRule rule2 = CreateRule(rule.RuleBlob, definition.Identity);
						flag = container.AddPolicy(definition, rule2);
						if (!flag)
						{
							UpdateMonitoringStatusCache(storedBinding, UnifiedPolicyMonitoringStage.Applied, "Success");
						}
						else
						{
							UpdateMonitoringStatusCache(storedBinding, UnifiedPolicyMonitoringStage.Applying, "Postponed");
						}
						Log(darTaskManager, $"Policy application applied successfully. Scope: {storedBinding.Scope}. DisplayName: {storedBinding.DisplayName}. Yielded: {flag}", DarExecutionLogClientIDs.BindingTask11);
					}
					catch (ComplianceTaskTransientException ex)
					{
						LogError(darTaskManager, ex, $"Policy application failed with transient failure. Scope: {storedBinding.Scope}. DisplayName: {storedBinding.DisplayName}.", DarExecutionLogClientIDs.BindingTask2);
						shouldRetry = true;
						text = ex.Message;
						unifiedPolicyErrorCode = ex.ErrorCode;
						bindingTransientErrors.Add(new BindingError(container.Id, text, unifiedPolicyErrorCode, shouldRetry));
					}
					catch (ComplianceTaskPermanentException ex2)
					{
						LogError(darTaskManager, ex2, $"Policy application failed with permanent failure. Scope: {storedBinding.Scope}. DisplayName: {storedBinding.DisplayName}.", DarExecutionLogClientIDs.BindingTask3);
						text = ex2.Message;
						unifiedPolicyErrorCode = ex2.ErrorCode;
						bindingPermanentErrors.Add(new BindingError(container.Id, text, unifiedPolicyErrorCode, shouldRetry));
					}
					catch (Exception ex3)
					{
						LogError(darTaskManager, ex3, $"Policy application failed with unknown failure. Scope: {storedBinding.Scope}. DisplayName: {storedBinding.DisplayName}.", DarExecutionLogClientIDs.BindingTask13);
						shouldRetry = true;
						text = ex3.Message;
						unifiedPolicyErrorCode = UnifiedPolicyErrorCode.Unknown;
						bindingTransientErrors.Add(new BindingError(container.Id, text, unifiedPolicyErrorCode, shouldRetry));
					}
				}
				else
				{
					string text2 = "Policy store not sync to most recent changes";
					Log(darTaskManager, text2, DarExecutionLogClientIDs.BindingTask4);
					shouldRetry = true;
					text = text2;
					unifiedPolicyErrorCode = UnifiedPolicyErrorCode.InternalError;
					bindingTransientErrors.Add(new BindingError(container.Id, text, unifiedPolicyErrorCode, shouldRetry));
				}
			}
			else if (container == null)
			{
				text = "Policy container does not exist";
				bindingTransientErrors.Add(new BindingError(string.Empty, text, UnifiedPolicyErrorCode.FailedToOpenContainer, shouldRetry: true));
			}
			if (!string.IsNullOrEmpty(text))
			{
				UpdateMonitoringStatusCache(storedBinding, UnifiedPolicyMonitoringStage.Applying, "Error", text);
			}
		}
		return flag;
	}

	private bool AddBinding(ComplianceItemContainer container, StoredBinding storedBinding, PolicyConfigProvider pcp, DarTaskManager darTaskManager, out bool yielded, ref bool byForceRetry)
	{
		List<BindingError> bindingTransientErrors = new List<BindingError>(4);
		List<BindingError> bindingPermanentErrors = new List<BindingError>(4);
		bool flag = false;
		if (container != null)
		{
			PolicyDefinitionConfig definition = pcp.FindByIdentity<PolicyDefinitionConfig>(storedBinding.DefinitionId);
			if (definition != null)
			{
				if (storedBinding != null && storedBinding.Scenario == PolicyScenario.Retention)
				{
					bindingPermanentErrors.Add(new BindingError(container.Id, "Retention is not a supported workload", UnifiedPolicyErrorCode.PolicyDefinitionInvalid, shouldRetry: false));
				}
				else
				{
					PolicyRuleConfig rule = pcp.FindByIdentity<PolicyRuleConfig>(storedBinding.RuleId);
					if (rule != null)
					{
						flag = ((!string.Equals(storedBinding.Scope, "All", StringComparison.InvariantCultureIgnoreCase) || storedBinding.Scenario == PolicyScenario.Hold) ? AddContainerBinding(container, storedBinding, pcp, darTaskManager, definition, rule, ref bindingTransientErrors, ref bindingPermanentErrors) : container.ForEachChildContainer((ComplianceItemContainer childContainer) => AddContainerBinding(childContainer, storedBinding, pcp, darTaskManager, definition, rule, ref bindingTransientErrors, ref bindingPermanentErrors), HandlerContainerBindingIterationError));
					}
					else
					{
						string text = "Policy rule does not exist";
						Log(darTaskManager, $"{text}: {storedBinding.RuleId}", DarExecutionLogClientIDs.BindingTask5);
						bindingTransientErrors.Add(new BindingError(container.Id, text, UnifiedPolicyErrorCode.InternalError, shouldRetry: true));
					}
				}
			}
			else
			{
				string text2 = "Policy definition does not exist";
				Log(darTaskManager, $"{text2}: {storedBinding.DefinitionId.ToString()}", DarExecutionLogClientIDs.BindingTask6);
				bindingTransientErrors.Add(new BindingError(container.Id, text2, UnifiedPolicyErrorCode.InternalError, shouldRetry: true));
			}
		}
		else
		{
			Log(darTaskManager, string.Format("{0}: {1}, {2}", "Policy container does not exist", storedBinding.Scope, storedBinding.DisplayName), DarExecutionLogClientIDs.BindingTask8);
			bindingTransientErrors.Add(new BindingError(string.Empty, "Policy container does not exist", UnifiedPolicyErrorCode.FailedToOpenContainer, shouldRetry: true));
		}
		yielded = flag;
		Log(darTaskManager, $"Finished process storebinding {storedBinding.DefinitionId.ToString()} on container {((container == null) ? string.Empty : container.Id)}. Yielded:{yielded}", DarExecutionLogClientIDs.BindingTask19);
		if (bindingPermanentErrors.Count != 0)
		{
			BindingError bindingError = bindingPermanentErrors[0];
			HandleCompletedBinding(storedBinding, bindingError.ErrorMessage, bindingError.ErrorCode);
			return false;
		}
		if (bindingTransientErrors.Count != 0)
		{
			BindingError bindingError2 = bindingTransientErrors[0];
			HandleCompletedBinding(storedBinding, bindingError2.ErrorMessage, bindingError2.ErrorCode);
			return true;
		}
		if (!byForceRetry)
		{
			byForceRetry = BindingTaskWorkloadDataManager.IsBindingTaskRetriable(this);
		}
		if (!flag && !byForceRetry)
		{
			HandleCompletedBinding(storedBinding, string.Empty, UnifiedPolicyErrorCode.Success);
		}
		return false;
	}

	private bool HandlerContainerBindingIterationError(ComplianceItemContainer container, Exception exception)
	{
		return false;
	}

	private bool RemoveBinding(ComplianceItemContainer container, StoredBinding storedBinding, PolicyConfigProvider pcp, DarTaskManager darTaskManager, out bool yielded, ref bool byForceRetry)
	{
		List<BindingError> bindingTransientErrors = new List<BindingError>(4);
		List<BindingError> bindingPermanentErrors = new List<BindingError>(4);
		bool flag = false;
		if (container != null)
		{
			if (storedBinding == null || storedBinding.Scenario != PolicyScenario.Retention)
			{
				flag = ((!string.Equals(storedBinding.Scope, "All", StringComparison.InvariantCultureIgnoreCase) || string.Equals(storedBinding.DisplayName, "AllPublicFolderUnderRoot", StringComparison.OrdinalIgnoreCase)) ? RemoveContainerBinding(container, storedBinding, pcp, darTaskManager, ref bindingTransientErrors, ref bindingPermanentErrors) : ((storedBinding.Scenario == PolicyScenario.Dlp || storedBinding.Scenario == PolicyScenario.Hold) ? RemoveContainerBinding(container, storedBinding, pcp, darTaskManager, ref bindingTransientErrors, ref bindingPermanentErrors) : container.ForEachChildContainer((ComplianceItemContainer childContainer) => RemoveContainerBinding(childContainer, storedBinding, pcp, darTaskManager, ref bindingTransientErrors, ref bindingPermanentErrors), HandlerContainerBindingIterationError)));
			}
			else
			{
				bindingPermanentErrors.Add(new BindingError(container.Id, "Retention is not a supported workload", UnifiedPolicyErrorCode.PolicyDefinitionInvalid, shouldRetry: false));
			}
		}
		else
		{
			darTaskManager.ServiceProvider.ExecutionLog.LogInformation("BindingTask", null, CorrelationId, string.Format("{0}: {1}, {2}", "Policy container does not exist", storedBinding.Scope, storedBinding.DisplayName), new KeyValuePair<string, object>("Tag", DarExecutionLogClientIDs.BindingTask9.ToString()));
			bindingTransientErrors.Add(new BindingError(string.Empty, "Policy container does not exist", UnifiedPolicyErrorCode.FailedToOpenContainer, shouldRetry: true));
		}
		yielded = flag;
		Log(darTaskManager, $"Finished process storebinding {storedBinding.DefinitionId.ToString()} on container {((container == null) ? string.Empty : container.Id)}. Yielded:{yielded}", DarExecutionLogClientIDs.BindingTask20);
		if (bindingTransientErrors.Count != 0)
		{
			BindingError bindingError = bindingTransientErrors[0];
			HandleCompletedBinding(storedBinding, bindingError.ErrorMessage, bindingError.ErrorCode);
			return true;
		}
		if (bindingPermanentErrors.Count != 0)
		{
			BindingError bindingError2 = bindingPermanentErrors[0];
			HandleCompletedBinding(storedBinding, bindingError2.ErrorMessage, bindingError2.ErrorCode);
			return false;
		}
		if (!byForceRetry)
		{
			byForceRetry = BindingTaskWorkloadDataManager.IsBindingTaskRetriable(this);
		}
		if (!flag && !byForceRetry)
		{
			HandleCompletedBinding(storedBinding, string.Empty, UnifiedPolicyErrorCode.Success);
		}
		return false;
	}

	private bool RemoveContainerBinding(ComplianceItemContainer container, StoredBinding storedBinding, PolicyConfigProvider pcp, DarTaskManager darTaskManager, ref List<BindingError> bindingTransientErrors, ref List<BindingError> bindingPermanentErrors)
	{
		UpdateMonitoringStatusCache(storedBinding, UnifiedPolicyMonitoringStage.Applying, "Started");
		bool flag = false;
		if (bindingTransientErrors.Count + bindingPermanentErrors.Count < 100 && container != null)
		{
			string text = string.Empty;
			try
			{
				PolicyRule originalRule = CreateRule(storedBinding.RuleBlob, storedBinding.DefinitionId);
				flag = container.RemovePolicy(storedBinding.DefinitionId, storedBinding.Scenario, originalRule);
				if (!flag)
				{
					UpdateMonitoringStatusCache(storedBinding, UnifiedPolicyMonitoringStage.Applied, "Success");
				}
				else
				{
					UpdateMonitoringStatusCache(storedBinding, UnifiedPolicyMonitoringStage.Applying, "Postponed");
				}
				Log(darTaskManager, $"Policy removal finished successfully.  Scope: {storedBinding.Scope}. DisplayName: {storedBinding.DisplayName}. Yielded: {flag}", DarExecutionLogClientIDs.BindingTask12);
			}
			catch (ComplianceTaskTransientException ex)
			{
				text = $"Policy removal failed with transient failure. Scope: {storedBinding.Scope}. DisplayName: {storedBinding.DisplayName}.";
				LogError(darTaskManager, ex, text, DarExecutionLogClientIDs.BindingTask15);
				bindingTransientErrors.Add(new BindingError(container.Id, ex.Message, ex.ErrorCode, shouldRetry: true));
			}
			catch (ComplianceTaskPermanentException ex2)
			{
				text = $"Policy removal failed with permanent failure. Scope: {storedBinding.Scope}. DisplayName: {storedBinding.DisplayName}.";
				LogError(darTaskManager, ex2, text, DarExecutionLogClientIDs.BindingTask16);
				bindingPermanentErrors.Add(new BindingError(container.Id, ex2.Message, ex2.ErrorCode, shouldRetry: false));
			}
			catch (Exception ex3)
			{
				text = $"Policy removal failed with unknown failure. Scope: {storedBinding.Scope}. DisplayName: {storedBinding.DisplayName}.";
				LogError(darTaskManager, ex3, text, DarExecutionLogClientIDs.BindingTask17);
				bindingTransientErrors.Add(new BindingError(container.Id, ex3.Message, UnifiedPolicyErrorCode.Unknown, shouldRetry: true));
			}
			if (!string.IsNullOrEmpty(text))
			{
				UpdateMonitoringStatusCache(storedBinding, UnifiedPolicyMonitoringStage.Applying, "Error", text);
			}
		}
		return flag;
	}

	private UnifiedPolicyStatus GetPolicyStatusFromPolicyConfig(PolicyConfigBase policyConfig, Guid? policyId, ConfigurationObjectType type, Mode mode)
	{
		UnifiedPolicyStatus unifiedPolicyStatus = new UnifiedPolicyStatus();
		unifiedPolicyStatus.ErrorCode = UnifiedPolicyErrorCode.Success;
		unifiedPolicyStatus.ErrorMessage = string.Empty;
		unifiedPolicyStatus.ObjectId = policyConfig.Identity;
		unifiedPolicyStatus.ParentObjectId = policyId;
		unifiedPolicyStatus.ObjectType = type;
		unifiedPolicyStatus.Version = policyConfig.Version;
		unifiedPolicyStatus.WhenProcessedUTC = DateTime.UtcNow;
		unifiedPolicyStatus.Mode = mode;
		unifiedPolicyStatus.Workload = policyConfig.Workload;
		return unifiedPolicyStatus;
	}

	private bool ForEachBindings(List<StoredBinding> bindingList, ProcessPolicyDelegate processPolicyDelegate, DarTaskManager darTaskManager, PolicyConfigProvider pcp, ref int skippedDueToNeedToRetry, ref bool byForceRetry, ref bool yielded)
	{
		while (skippedDueToNeedToRetry < bindingList.Count)
		{
			if (!ShouldContinue(darTaskManager))
			{
				return false;
			}
			StoredBinding storedBinding = bindingList[skippedDueToNeedToRetry];
			ComplianceItemContainer complianceItemContainer = null;
			try
			{
				bool flag = false;
				try
				{
					complianceItemContainer = ((storedBinding.Scenario != PolicyScenario.Dlp && ((storedBinding.Scenario != PolicyScenario.Hold && storedBinding.Scenario != PolicyScenario.CaseHold) || (storedBinding.Workload != Workload.Exchange && storedBinding.Workload != Workload.PublicFolder && storedBinding.Workload != Workload.Skype))) ? ComplianceServiceProvider.GetComplianceItemContainer(base.TenantId, storedBinding.Scope, storedBinding.Workload, storedBinding.IsExempt) : ComplianceServiceProvider.GetComplianceItemContainer(base.TenantId, new BindingMetadata
					{
						ImmutableIdentity = storedBinding.Scope,
						Type = storedBinding.BindingType,
						Workload = storedBinding.Workload,
						DisplayName = storedBinding.DisplayName,
						Name = storedBinding.Name
					}, storedBinding.IsExempt));
				}
				catch (PolicyEvaluationPermanentException)
				{
					flag = false;
					complianceItemContainer = null;
				}
				if (complianceItemContainer != null)
				{
					complianceItemContainer.PolicyApplicationMonitor = MonitorManager;
					complianceItemContainer.PolicyApplicationContext = new ComplianceService.PolicyApplicationContext
					{
						PolicyLastModifiedUtc = storedBinding.PolicyLastModifiedUtc,
						HostStateProvider = new DarPolicyEvaluationHostStateProvider(this, darTaskManager)
					};
					flag = processPolicyDelegate(complianceItemContainer, storedBinding, pcp, darTaskManager, out yielded, ref byForceRetry);
					if (yielded)
					{
						return false;
					}
				}
				else if (Bindings.CompletedBindings != null && Bindings.CompletedBindings.ContainsKey(storedBinding.BindingId))
				{
					Bindings.CompletedBindings.Remove(storedBinding.BindingId);
				}
				if (flag || byForceRetry)
				{
					skippedDueToNeedToRetry++;
				}
				else
				{
					bindingList.RemoveAt(skippedDueToNeedToRetry);
				}
			}
			finally
			{
				if (complianceItemContainer != null)
				{
					complianceItemContainer.Dispose();
					complianceItemContainer = null;
				}
			}
		}
		return true;
	}

	private void HandleCompletedBinding(StoredBinding storedBinding, string errorMessage, UnifiedPolicyErrorCode errorCode)
	{
		UnifiedPolicyStatus policyStatusFromBinding = GetPolicyStatusFromBinding(storedBinding);
		if (!string.IsNullOrEmpty(errorMessage))
		{
			policyStatusFromBinding.ErrorMessage = errorMessage;
			policyStatusFromBinding.ErrorCode = errorCode;
		}
		if (Bindings.CompletedBindings.ContainsKey(policyStatusFromBinding.ObjectId))
		{
			policyStatusFromBinding.Mode = Bindings.CompletedBindings[policyStatusFromBinding.ObjectId].Mode;
			if (policyStatusFromBinding.Mode == Mode.PendingDeletion && policyStatusFromBinding.ErrorCode == UnifiedPolicyErrorCode.Success)
			{
				policyStatusFromBinding.Mode = Mode.Deleted;
			}
		}
		Bindings.CompletedBindings[policyStatusFromBinding.ObjectId] = policyStatusFromBinding;
	}

	private UnifiedPolicyStatus GetPolicyStatusFromBinding(StoredBinding binding)
	{
		UnifiedPolicyStatus unifiedPolicyStatus = new UnifiedPolicyStatus();
		unifiedPolicyStatus.ObjectId = binding.BindingId;
		unifiedPolicyStatus.ObjectType = ConfigurationObjectType.Scope;
		unifiedPolicyStatus.ParentObjectId = binding.DefinitionId;
		unifiedPolicyStatus.Version = binding.BindingVersion;
		unifiedPolicyStatus.WhenProcessedUTC = DateTime.UtcNow;
		unifiedPolicyStatus.ErrorCode = UnifiedPolicyErrorCode.Success;
		unifiedPolicyStatus.ErrorMessage = string.Empty;
		unifiedPolicyStatus.Workload = binding.Workload;
		return unifiedPolicyStatus;
	}

	private void InsertBinding(List<StoredBinding> bindings, PolicyDefinitionConfig definition, PolicyRuleConfig rule, PolicyBindingConfig binding, PolicyRuleConfig originalRule = null)
	{
		if (definition == null)
		{
			throw new ArgumentNullException("definition");
		}
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		_ = DateTime.MinValue;
		_ = DateTime.MinValue;
		Guid definitionVersion = Guid.Empty;
		Guid ruleVersion = Guid.Empty;
		Guid bindingVersion = Guid.Empty;
		string ruleBlob = null;
		if (definition.Version != null)
		{
			definitionVersion = definition.Version.InternalStorage;
		}
		if (rule.Version != null)
		{
			ruleVersion = rule.Version.InternalStorage;
		}
		if (binding.Version != null)
		{
			bindingVersion = binding.Version.InternalStorage;
		}
		if (originalRule != null)
		{
			RuleParser ruleParser = ComplianceServiceProvider.GetRuleParser();
			RuleCreator ruleCreator = ComplianceServiceProvider.GetRuleCreator();
			string text = null;
			string text2 = null;
			if (ruleCreator != null)
			{
				RulePackageData data = PolicyUtils.ConvertStorageRuleToUpeRule(originalRule, definition);
				text2 = new RuleWriter(new VersionTable()).GetRuleXml(data);
			}
			if (ruleParser != null)
			{
				PolicyRule rule2 = PolicyUtils.ConvertStorageRuleToUpeRule(originalRule, ruleParser, definition);
				text = new RuleSerializer().SaveRuleToString(rule2);
			}
			if (ruleParser != null && ruleCreator != null)
			{
				ComplianceServiceProvider.GetWorkloadExtensibility().ExecutionLog.LogInformation("BindingTaskSerializeSideBySide", originalRule.CreatedBy, originalRule.Identity.ToString(), $"Legacy Rule = {text ?? string.Empty}, New Rule = {text2 ?? string.Empty}");
			}
			ruleBlob = text ?? text2;
		}
		DateTime? policyLastModifiedUtc = new DateTime?[3] { definition.WhenChangedUTC, rule.WhenChangedUTC, binding.WhenChangedUTC }.Max();
		bindings.Add(new StoredBinding(definition.Identity, definitionVersion, rule.Identity, ruleVersion, binding.Identity, bindingVersion, binding.Scope.ImmutableIdentity, binding.Scope.DisplayName, binding.Scope.Name, definition.Scenario, binding.Workload, binding.Scope.Type, ruleBlob, policyLastModifiedUtc, binding.IsExempt));
	}

	private void PublishStatus()
	{
		bool flag = Bindings.TriggerObjectStatus.Mode == Mode.PendingDeletion;
		bool flag2 = true;
		foreach (UnifiedPolicyStatus value in Bindings.CompletedBindings.Values)
		{
			if (value.ErrorCode != UnifiedPolicyErrorCode.Success)
			{
				flag2 = false;
			}
			else if (value.Mode == Mode.PendingDeletion)
			{
				value.Mode = Mode.Deleted;
			}
		}
		if (flag && flag2)
		{
			Bindings.TriggerObjectStatus.Mode = Mode.Deleted;
		}
		using PolicyConfigProvider policyConfigProvider = ComplianceServiceProvider.GetPolicyStore(base.TenantId);
		policyConfigProvider.PublishStatus(GetCompletedBindings());
	}

	private void Log(DarTaskManager darTaskManager, string msg, DarExecutionLogClientIDs tag)
	{
		darTaskManager.ServiceProvider.ExecutionLog.LogInformation("BindingTask", base.TenantId, CorrelationId, msg, new KeyValuePair<string, object>("Tag", tag.ToString()));
	}

	private void LogError(DarTaskManager darTaskManager, Exception ex, string msg, DarExecutionLogClientIDs tag)
	{
		darTaskManager.ServiceProvider.ExecutionLog.LogError("BindingTask", base.TenantId, CorrelationId, ex, msg, new KeyValuePair<string, object>("Tag", tag.ToString()));
	}

	private void LogReliabilityMonitorStart(DarTaskManager darTaskManager, string msg)
	{
		if (ShouldLogReliabilityMetrics)
		{
			darTaskManager.ServiceProvider.ExecutionLog.LogReliabilityStart("BindingTask", base.TenantId, CorrelationId, msg, new KeyValuePair<string, object>(ExecutionLog.DarTaskIdName, base.Id));
		}
	}

	private void LogReliabilityMonitorResult(DarTaskManager darTaskManager, string msg, DarTaskExecutionResult? executionResult, Exception exception = null)
	{
		if (ShouldLogReliabilityMetrics)
		{
			KeyValuePair<string, object>[] customData = ((!executionResult.HasValue) ? new KeyValuePair<string, object>[1]
			{
				new KeyValuePair<string, object>(ExecutionLog.DarTaskIdName, base.Id)
			} : new KeyValuePair<string, object>[2]
			{
				new KeyValuePair<string, object>(ExecutionLog.DarTaskIdName, base.Id),
				new KeyValuePair<string, object>(ExecutionLog.DarTaskResultTypeName, executionResult.Value)
			});
			darTaskManager.ServiceProvider.ExecutionLog.LogReliabilityResult("BindingTask", base.TenantId, CorrelationId, msg, exception, customData);
		}
	}

	private void LogReliabilityMonitorEnd(DarTaskManager darTaskManager, string msg, Exception exception = null)
	{
		if (ShouldLogReliabilityMetrics)
		{
			darTaskManager.ServiceProvider.ExecutionLog.LogReliabilityEnd("BindingTask", base.TenantId, CorrelationId, msg, exception, new KeyValuePair<string, object>(ExecutionLog.DarTaskIdName, base.Id));
		}
	}

	private PolicyRule CreateRule(string ruleBlob, Guid policyId)
	{
		PolicyRule policyRule = null;
		if (!string.IsNullOrWhiteSpace(ruleBlob))
		{
			RuleParser ruleParser = ComplianceServiceProvider.GetRuleParser();
			RuleCreator ruleCreator = ComplianceServiceProvider.GetRuleCreator();
			if (ruleParser != null)
			{
				policyRule = ruleParser.GetRule(ruleBlob);
			}
			else if (ruleCreator != null)
			{
				RuleCreatorContext ruleCreatorContext = new RuleCreatorContext(base.TenantId ?? string.Empty);
				Policy policy = new Policy(policyId, new Rule
				{
					RuleXmlBlob = ruleBlob
				});
				policyRule = ruleCreator.ConstructRules(ruleCreatorContext, new Policy[1] { policy }).FirstOrDefault();
			}
			if (policyRule == null)
			{
				throw new CompliancePolicyParserException("Policy could not be parsed");
			}
		}
		return policyRule;
	}
}
