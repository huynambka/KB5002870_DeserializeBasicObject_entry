using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class WorkflowUsageLogger
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal static void LogWorkflowUsage(WorkflowTelemetryEntry telemetryEntry)
	{
		ULS.SendTraceTag(542605u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LogWorkflowUsage(WorkflowTelemetryEntry)");
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (null == local)
			{
				ULS.SendTraceTag(542606u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not get the usage manager for telemetry logging");
			}
			else if (!local.LogUsage(telemetryEntry))
			{
				ULS.SendTraceTag(542607u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not write workflow telemetry usage entry to log");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(542608u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not log telemetry data. Exception: {0}", new object[1] { ex.Message }));
		}
	}
}
