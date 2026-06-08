using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002529 RID: 9513
	internal class WorflowTelemetryMonitoredScope : SPMonitoredScope
	{
		// Token: 0x060175BC RID: 95676 RVA: 0x008EB324 File Offset: 0x008E9524
		public WorflowTelemetryMonitoredScope(SPWorkflow workflow)
			: base("WorkflowTelemetryScope", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPRequestUsageCounter(100),
				new SPSqlQueryCounter(1000),
				new SPExecutionTimeCounter(2147483647U),
				new SPServiceCallCounter(int.MaxValue)
			})
		{
			ULS.SendTraceTag(542609U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WorkflowTelemetryMonitoredScope(SPWorkflow)");
			if (workflow == null)
			{
				throw new ArgumentNullException("workflow");
			}
			this.workflow = workflow;
			this.workflow.TelemetryEntry = WorkflowTelemetryEntry.CreateTelemetryEntryFromWorkflow(this.workflow);
			this.executionStart = DateTime.Now.ToUniversalTime();
		}

		// Token: 0x060175BD RID: 95677 RVA: 0x008EB3CC File Offset: 0x008E95CC
		protected override void OnDisposing()
		{
			ULS.SendTraceTag(542610U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Closing WorkflowTelemetryMonitoredScope");
			try
			{
				WorkflowTelemetryEntry telemetryEntry = this.workflow.TelemetryEntry;
				telemetryEntry.WorkflowStartTime = this.executionStart;
				telemetryEntry.WorkflowEndTime = DateTime.UtcNow;
				ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = base.GetMonitor<SPExecutionTimeCounter>();
				telemetryEntry.ExecutionTime = Convert.ToInt64(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				ispscopedPerformanceMonitor = base.GetMonitor<SPRequestUsageCounter>();
				telemetryEntry.RequestCount = (int)Convert.ToInt16(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				ispscopedPerformanceMonitor = base.GetMonitor<SPSqlQueryCounter>();
				telemetryEntry.QueryCount = (int)Convert.ToInt16(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				telemetryEntry.QueryDuration = Convert.ToInt64((ispscopedPerformanceMonitor as SPSqlQueryCounter).TotalDuration);
				ispscopedPerformanceMonitor = base.GetMonitor<SPServiceCallCounter>();
				telemetryEntry.ServiceCallCount = (int)Convert.ToInt16(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				telemetryEntry.ServiceCallDuration = Convert.ToInt64((ispscopedPerformanceMonitor as SPServiceCallCounter).TotalDuration);
				WorkflowUsageLogger.LogWorkflowUsage(this.workflow.TelemetryEntry);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(542611U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not log telemetry data. Exception: {0}", new object[] { ex.Message }));
			}
			base.OnDisposing();
		}

		// Token: 0x0400F16A RID: 61802
		private SPWorkflow workflow;

		// Token: 0x0400F16B RID: 61803
		private DateTime executionStart;
	}
}
