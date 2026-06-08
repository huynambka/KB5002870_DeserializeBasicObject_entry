using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.Monitor;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class PolicyEvaluationContext
{
	private string correlationId;

	public ComplianceItem SourceItem { get; internal set; }

	public ComplianceItemPagedReader ComplianceItemPagedReader { get; set; }

	public IClassificationRuleStore ClassificationStore { get; set; }

	public string TenantId { get; set; }

	public PolicyRuleErrorAction RuleErrorAction { get; set; }

	public ExecutionLog ExecutionLog { get; set; }

	public IAuditor Auditor { get; set; }

	public ICollection<PolicyRule> Rules { get; set; }

	public ITracer Tracer { get; set; }

	public PolicyRule CurrentRule { get; set; }

	public Guid CurrentPolicyId { get; set; }

	public RulesEvaluationHistory RulesEvaluationHistory { get; set; }

	public PolicyApplicationMode ApplicationMode { get; set; }

	public string CurrentStage { get; private set; }

	public IPolicyParserFactory PolicyParserFactory { get; set; }

	public ITypeRegistration TypeRegistration { get; set; }

	public CreationContext CreationContext { get; set; }

	public HostStateProvider HostStateProvider { get; set; }

	public PolicyApplicationMonitorManager PolicyEvaluationMonitor { get; set; }

	public DateTime? PolicyLastModifiedUtc { get; set; }

	public string CorrelationId
	{
		get
		{
			return correlationId;
		}
		set
		{
			correlationId = (string.IsNullOrWhiteSpace(value) ? Guid.NewGuid().ToString() : value);
		}
	}

	public SessionCache SessionCache { get; private set; }

	internal List<AsyncOperationRequest> AsyncOperationRequests { get; private set; }

	internal ItemProcessingResult PolicyEvaluationResult { get; set; }

	private PolicyEvaluationContext()
	{
		CorrelationId = Guid.NewGuid().ToString();
		CurrentStage = "Default";
	}

	public static PolicyEvaluationContext Create(ComplianceItem sourceItem)
	{
		return Create(sourceItem, null, null, null, "Default");
	}

	public static PolicyEvaluationContext Create(ComplianceItem sourceItem, string correlationId, ExecutionLog executionLog)
	{
		return Create(sourceItem, correlationId, executionLog, null, "Default");
	}

	public static PolicyEvaluationContext Create(ComplianceItem sourceItem, IAuditor auditor)
	{
		return Create(sourceItem, null, null, auditor, "Default");
	}

	public static PolicyEvaluationContext Create(ComplianceItem sourceItem, string correlationId, ExecutionLog executionLog, IAuditor auditor)
	{
		return Create(sourceItem, correlationId, executionLog, auditor, "Default");
	}

	public static PolicyEvaluationContext Create(ComplianceItem sourceItem, string correlationId, ExecutionLog executionLog, IAuditor auditor, string currentStage)
	{
		ArgumentValidator.ThrowIfNull("sourceItem", sourceItem);
		ArgumentValidator.ThrowIfNullOrWhiteSpace("currentStage", currentStage);
		if (executionLog != null && string.IsNullOrWhiteSpace(correlationId))
		{
			throw new ArgumentException("correlationId must not be empty or null if ExecutionLog is supplied");
		}
		PolicyEvaluationContext policyEvaluationContext = new PolicyEvaluationContext();
		policyEvaluationContext.SourceItem = sourceItem;
		policyEvaluationContext.ExecutionLog = executionLog;
		policyEvaluationContext.Auditor = auditor;
		policyEvaluationContext.RulesEvaluationHistory = new RulesEvaluationHistory();
		policyEvaluationContext.ApplicationMode = PolicyApplicationMode.ExecuteAction;
		policyEvaluationContext.CorrelationId = correlationId;
		policyEvaluationContext.SessionCache = new SessionCache();
		policyEvaluationContext.CurrentStage = currentStage;
		return policyEvaluationContext;
	}

	public static PolicyEvaluationContext Create(ComplianceItemPagedReader complianceItemPagedReader)
	{
		return Create(complianceItemPagedReader, null, null, null, "Default");
	}

	public static PolicyEvaluationContext Create(ComplianceItemPagedReader complianceItemPagedReader, string correlationId, ExecutionLog executionLog)
	{
		return Create(complianceItemPagedReader, correlationId, executionLog, null, "Default");
	}

	public static PolicyEvaluationContext Create(ComplianceItemPagedReader complianceItemPagedReader, IAuditor auditor)
	{
		return Create(complianceItemPagedReader, null, null, auditor, "Default");
	}

	public static PolicyEvaluationContext Create(ComplianceItemPagedReader complianceItemPagedReader, string correlationId, ExecutionLog executionLog, IAuditor auditor)
	{
		return Create(complianceItemPagedReader, null, null, auditor, "Default");
	}

	public static PolicyEvaluationContext Create(ComplianceItemPagedReader complianceItemPagedReader, string correlationId, ExecutionLog executionLog, IAuditor auditor, string currentStage)
	{
		ArgumentValidator.ThrowIfNull("complianceItemPagedReader", complianceItemPagedReader);
		ArgumentValidator.ThrowIfNullOrWhiteSpace("currentStage", currentStage);
		if (executionLog != null && string.IsNullOrWhiteSpace(correlationId))
		{
			throw new ArgumentException("correlationId must not be empty or null if ExecutionLog is supplied");
		}
		PolicyEvaluationContext policyEvaluationContext = new PolicyEvaluationContext();
		policyEvaluationContext.ComplianceItemPagedReader = complianceItemPagedReader;
		policyEvaluationContext.ExecutionLog = executionLog;
		policyEvaluationContext.Auditor = auditor;
		policyEvaluationContext.ApplicationMode = PolicyApplicationMode.ExecuteAction;
		policyEvaluationContext.RulesEvaluationHistory = new RulesEvaluationHistory();
		policyEvaluationContext.CorrelationId = correlationId;
		policyEvaluationContext.SessionCache = new SessionCache();
		policyEvaluationContext.CurrentStage = currentStage;
		return policyEvaluationContext;
	}

	public void SetConditionEvaluationMode(ConditionEvaluationMode mode)
	{
		foreach (PolicyRule rule in Rules)
		{
			SetConditionTreeEvaluationMode(rule.Condition, mode);
		}
	}

	public void TraceAndLogVerbose(string contextDataFormat, params object[] args)
	{
		if (Tracer != null)
		{
			Tracer.TraceDebug(contextDataFormat, args);
		}
		if (ExecutionLog != null)
		{
			ExecutionLog.LogOneEntry("UPE", TenantId, CorrelationId, ExecutionLog.EventType.Verbose, string.Empty, string.Format(contextDataFormat, args), null);
		}
	}

	public void TraceAndLogInformation(string contextDataFormat, params object[] args)
	{
		if (Tracer != null)
		{
			Tracer.TraceDebug(contextDataFormat, args);
		}
		if (ExecutionLog != null)
		{
			ExecutionLog.LogOneEntry("UPE", TenantId, CorrelationId, ExecutionLog.EventType.Information, string.Empty, string.Format(contextDataFormat, args), null);
		}
	}

	public void TraceAndLogError(Exception ex, string contextDataFormat, params object[] args)
	{
		if (Tracer != null)
		{
			Tracer.TraceDebug(contextDataFormat, args);
		}
		if (ExecutionLog != null)
		{
			ExecutionLog.LogOneEntry("UPE", TenantId, CorrelationId, ExecutionLog.EventType.Error, string.Empty, string.Format(contextDataFormat, args), ex);
		}
	}

	public void AddPendingAsyncOperation(Guid id, Func<PolicyEvaluationContext, Task<object>> taskFn)
	{
		if (AsyncOperationRequests == null)
		{
			AsyncOperationRequests = new List<AsyncOperationRequest>();
		}
		AsyncOperationRequests.Add(new AsyncOperationRequest(id, taskFn));
	}

	private static void SetConditionTreeEvaluationMode(Condition condition, ConditionEvaluationMode mode)
	{
		condition.EvaluationMode = mode;
		if (condition is OrCondition orCondition)
		{
			{
				foreach (Condition subCondition in orCondition.SubConditions)
				{
					SetConditionTreeEvaluationMode(subCondition, mode);
				}
				return;
			}
		}
		if (!(condition is AndCondition andCondition))
		{
			return;
		}
		foreach (Condition subCondition2 in andCondition.SubConditions)
		{
			SetConditionTreeEvaluationMode(subCondition2, mode);
		}
	}
}
