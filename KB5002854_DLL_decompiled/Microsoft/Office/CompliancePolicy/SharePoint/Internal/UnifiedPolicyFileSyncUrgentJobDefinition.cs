using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("8f0f7ad7-cab0-4cb3-9e5d-99eea1f5a4c7")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class UnifiedPolicyFileSyncUrgentJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string JobName = "UnifiedPolicyFileSyncUrgentJobDefinition";

	internal static readonly string ScheduleIntervalString = "every 15 minutes";

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.UnifiedPolicyFileSyncUrgentTimerJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.UnifiedFileSyncUrgentTimerJobDescription);

	public UnifiedPolicyFileSyncUrgentJobDefinition()
	{
	}

	public UnifiedPolicyFileSyncUrgentJobDefinition(SPWebApplication webApp)
		: base("UnifiedPolicyFileSyncUrgentJobDefinition", webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		if (jobState == null)
		{
			throw new ArgumentNullException("jobState");
		}
		if (!UnifiedPolicyFileSyncJobDefinition.CanExecute(contentDatabase, jobState))
		{
			return;
		}
		try
		{
			ProcessUrgentWorkItems(contentDatabase, jobState);
		}
		catch (Win32Exception ex)
		{
			ULS.SendTraceTag(19763592u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "UnifiedPolicyFileSyncUrgentJobDefinition.Execute :: got intermittent error {0}.", ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(19763593u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicyFileSyncUrgentJobDefinition.Execute :: got exception {0}.", ex2);
		}
	}

	private static void ProcessUrgentWorkItems(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		IEnumerable<SPWorkItem> urgentWorkItems = SPFileSyncUtility.GetUrgentWorkItems(contentDatabase);
		int num = urgentWorkItems.Count();
		ULS.SendTraceTag(19763594u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyFileSyncUrgentJobDefinition.ProcessUrgentWorkItems :: found {0} work items.", num);
		if (num > 0)
		{
			UnifiedPolicyFileSyncJobDefinition.SortAndProcessWorkItems(urgentWorkItems, (SPWorkItem w) => w.DeliveryDate <= DateTime.UtcNow, () => jobState.ShouldStop, new SPHostStateProvider(jobState), "UnifiedPolicyFileSyncUrgentJobDefinition.ProcessUrgentWorkItems ::");
		}
	}
}
