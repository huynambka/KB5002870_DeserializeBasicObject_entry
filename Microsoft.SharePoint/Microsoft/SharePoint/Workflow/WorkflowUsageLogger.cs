using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002528 RID: 9512
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class WorkflowUsageLogger
	{
		// Token: 0x060175BB RID: 95675 RVA: 0x008EB274 File Offset: 0x008E9474
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		internal static void LogWorkflowUsage(WorkflowTelemetryEntry telemetryEntry)
		{
			ULS.SendTraceTag(542605U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LogWorkflowUsage(WorkflowTelemetryEntry)");
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (null == local)
				{
					ULS.SendTraceTag(542606U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not get the usage manager for telemetry logging");
				}
				else if (!local.LogUsage(telemetryEntry))
				{
					ULS.SendTraceTag(542607U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not write workflow telemetry usage entry to log");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(542608U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not log telemetry data. Exception: {0}", new object[] { ex.Message }));
			}
		}
	}
}
