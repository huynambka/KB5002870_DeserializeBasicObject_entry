using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.SharePoint.Dar;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("CA912AEC-B4AC-4BF0-9F92-D1BAB96DF9BA")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class PolicyProcessingJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string JobName = "PolicyProcessing";

	public override bool EnableBackup => true;

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.PolicyProcessingJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.PolicyProcessingJobDescription);

	public PolicyProcessingJobDefinition()
	{
	}

	public PolicyProcessingJobDefinition(SPWebApplication webApp)
		: base("PolicyProcessing", webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		InternalExecute(contentDatabase, jobState, skipFlightCheck: false);
	}

	public static void Execute(SPContentDatabase contentDatabase, bool skipFlightCheck = false)
	{
		InternalExecute(contentDatabase, null, skipFlightCheck);
	}

	private static void InternalExecute(SPContentDatabase contentDatabase, SPJobState jobState, bool skipFlightCheck)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		TimeSpan maxRunTime = TimeSpan.FromMinutes(1440.0);
		DateTime utcNow = DateTime.UtcNow;
		ULS.SendTraceTag(6608195u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Processing Job has started");
		if (skipFlightCheck)
		{
			ULS.SendTraceTag(6608196u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Skipping flight check for IPPolicyProcessing flight");
		}
		else if (!SPComplianceUtility.IsPolicyProcessingFlightEnabled())
		{
			ULS.SendTraceTag(6608197u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Skipping Policy Processing as IPPolicyProcessing flight is not enabled");
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("Policy Processing Job");
		try
		{
			if (GetWorkItemCount(contentDatabase) == 0)
			{
				ULS.SendTraceTag(6608198u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Processing: No TimerJob WorkItems found for Content Database: {0}. Skipping processing", ((SPPersistedObject)contentDatabase).Name);
				return;
			}
			ULS.SendTraceTag(6608199u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Processing: Content Database: {0} has a  TimerJob WorkItem. Trying to dequeue tasks", ((SPPersistedObject)contentDatabase).Name);
			SPDarServiceProvider sPDarServiceProvider = null;
			DarTaskManager darTaskManager = null;
			bool flag = false;
			sPDarServiceProvider = new SPDarServiceProvider(contentDatabase, jobState);
			darTaskManager = new DarTaskManager(sPDarServiceProvider);
			while (!flag && (jobState == null || !jobState.ShouldStop))
			{
				flag = SPRunDarTasksUtil.RunDarTasks(darTaskManager, DarTaskCategory.Medium, "PolicyProcessing", maxRunTime, utcNow, jobState);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(6608200u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Processing Job has finished.\nTime Spent: {0}. Content database {1}.", DateTime.UtcNow.Subtract(utcNow).ToString(), ((SPPersistedObject)contentDatabase).Name);
	}

	private static int GetWorkItemCount(SPContentDatabase contentDatabase)
	{
		return SPWorkItemCollection.GetWorkItemCount(contentDatabase, SPComplianceConstants.DarTaskInfoWorkItemType);
	}
}
