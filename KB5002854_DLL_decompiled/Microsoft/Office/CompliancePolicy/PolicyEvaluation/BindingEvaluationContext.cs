using System;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class BindingEvaluationContext
{
	public ComplianceItem SourceItem { get; internal set; }

	public string TenantId { get; internal set; }

	public ExecutionLog ExecutionLog { get; internal set; }

	public BindingEvaluationContext(ComplianceItem sourceItem, string tenantId, ExecutionLog executionLog)
	{
		ArgumentValidator.ThrowIfNull("sourceItem", sourceItem);
		SourceItem = sourceItem;
		TenantId = tenantId;
		ExecutionLog = executionLog;
	}

	public void TraceAndLogVerbose(string contextDataFormat, params object[] args)
	{
		if (ExecutionLog != null)
		{
			ExecutionLog.LogOneEntry("BindingEvaluation", TenantId, string.Empty, ExecutionLog.EventType.Verbose, string.Empty, string.Format(contextDataFormat, args), null);
		}
	}

	public void TraceAndLogInformation(string contextDataFormat, params object[] args)
	{
		if (ExecutionLog != null)
		{
			ExecutionLog.LogOneEntry("BindingEvaluation", TenantId, string.Empty, ExecutionLog.EventType.Information, string.Empty, string.Format(contextDataFormat, args), null);
		}
	}

	public void TraceAndLogError(Exception ex, string contextDataFormat, params object[] args)
	{
		if (ExecutionLog != null)
		{
			ExecutionLog.LogOneEntry("BindingEvaluation", TenantId, string.Empty, ExecutionLog.EventType.Error, string.Empty, string.Format(contextDataFormat, args), ex);
		}
	}
}
