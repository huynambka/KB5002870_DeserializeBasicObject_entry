using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

internal class WorflowTelemetryMonitoredScope : SPMonitoredScope
{
	private SPWorkflow workflow;

	private DateTime executionStart;

	public WorflowTelemetryMonitoredScope(SPWorkflow workflow)
		: base("WorkflowTelemetryScope", TraceSeverity.Medium, new SPRequestUsageCounter(100), new SPSqlQueryCounter(1000), new SPExecutionTimeCounter(2147483647u), new SPServiceCallCounter(int.MaxValue))
	{
		ULS.SendTraceTag(542609u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WorkflowTelemetryMonitoredScope(SPWorkflow)");
		if (workflow == null)
		{
			throw new ArgumentNullException("workflow");
		}
		this.workflow = workflow;
		this.workflow.TelemetryEntry = WorkflowTelemetryEntry.CreateTelemetryEntryFromWorkflow(this.workflow);
		executionStart = DateTime.Now.ToUniversalTime();
	}

	protected override void OnDisposing()
	{
		ULS.SendTraceTag(542610u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Closing WorkflowTelemetryMonitoredScope");
		try
		{
			WorkflowTelemetryEntry telemetryEntry = workflow.TelemetryEntry;
			telemetryEntry.WorkflowStartTime = executionStart;
			telemetryEntry.WorkflowEndTime = DateTime.UtcNow;
			ISPScopedPerformanceMonitor monitor = GetMonitor<SPExecutionTimeCounter>();
			telemetryEntry.ExecutionTime = Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture);
			monitor = GetMonitor<SPRequestUsageCounter>();
			telemetryEntry.RequestCount = Convert.ToInt16(monitor.Value, CultureInfo.InvariantCulture);
			monitor = GetMonitor<SPSqlQueryCounter>();
			telemetryEntry.QueryCount = Convert.ToInt16(monitor.Value, CultureInfo.InvariantCulture);
			telemetryEntry.QueryDuration = Convert.ToInt64((monitor as SPSqlQueryCounter).TotalDuration);
			monitor = GetMonitor<SPServiceCallCounter>();
			telemetryEntry.ServiceCallCount = Convert.ToInt16(monitor.Value, CultureInfo.InvariantCulture);
			telemetryEntry.ServiceCallDuration = Convert.ToInt64((monitor as SPServiceCallCounter).TotalDuration);
			WorkflowUsageLogger.LogWorkflowUsage(workflow.TelemetryEntry);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(542611u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not log telemetry data. Exception: {0}", new object[1] { ex.Message }));
		}
		base.OnDisposing();
	}
}
