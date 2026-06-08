using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.SharePoint.Dar;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("E3A7BDD3-9B16-4E40-96C1-06F42E8D7AA8")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class HiPriPolicyProcessingMuxJobDefinition : DarMuxJobDefinition<HiPriPolicyProcessingMuxJobDefinition>
{
	public static string DefaultName => "HiPriPolicyProcessingMuxJob";

	public static int MaxJobCount
	{
		get
		{
			if (!SPGlobal.IsSPO)
			{
				return 1;
			}
			return 5;
		}
	}

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.HiPriPolicyProcessingMuxJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.HiPriPolicyProcessingMuxJobDescription);

	protected override bool FlightingEnabled => true;

	public HiPriPolicyProcessingMuxJobDefinition()
		: base(DefaultName, MaxJobCount)
	{
	}

	public HiPriPolicyProcessingMuxJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, DefaultName, MaxJobCount)
	{
	}

	protected override void Process(SPContentDatabase contentDatabase, SPJobState jobState, DateTime startTime)
	{
		ULS.SendTraceTag(9281754u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[HiPriPolicyProcessingMuxJob] High priority policy processing multiplexer job has started.");
		bool flag = false;
		int num = 0;
		bool flag2 = SPComplianceUtility.IsDLPExpressLaneMuxFlightEnabled();
		if (flag2)
		{
			ULS.SendTraceTag(18474849u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "HiPriPolicy processing multiplexer job runs under express mode.");
		}
		else
		{
			ULS.SendTraceTag(18474850u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "HiPriPolicy processing multiplexer job runs under normal mode.");
		}
		SPDarServiceProvider darServiceProvider = new SPDarServiceProvider(contentDatabase, jobState, flag2);
		DarTaskManager taskManager = new DarTaskManager(darServiceProvider);
		while (!flag && (jobState == null || !jobState.ShouldStop))
		{
			flag = SPRunDarTasksUtil.RunDarTasks(taskManager, DarTaskCategory.High, ((SPPersistedObject)this).Name, base.MaxRunTime, startTime, jobState);
			num++;
		}
		ULS.SendTraceTag(9281755u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[HiPriPolicyProcessingMuxJob] High priority policy processing multiplexer job has finished. Time Spent: {0}. Task processed: {1:n0}.", DateTime.UtcNow.Subtract(startTime).ToString(), num);
	}
}
