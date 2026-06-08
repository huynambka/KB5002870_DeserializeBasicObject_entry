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

[Guid("67459098-72F4-421C-B142-9F2D8648F48C")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DarProcessingMuxJobDefinition : DarMuxJobDefinition<DarProcessingMuxJobDefinition>
{
	public static string DefaultName => "DarProcessingMuxJob";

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

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.DarProcessingMuxJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.DarProcessingMuxJobDescription);

	protected override bool FlightingEnabled => true;

	public DarProcessingMuxJobDefinition()
		: base(DefaultName, MaxJobCount)
	{
	}

	public DarProcessingMuxJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, DefaultName, MaxJobCount)
	{
	}

	protected override void Process(SPContentDatabase contentDatabase, SPJobState jobState, DateTime startTime)
	{
		ULS.SendTraceTag(9281794u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[DarProcessingMuxJob] Dar task processing multiplexer job has started.");
		bool flag = false;
		int num = 0;
		SPDarServiceProvider darServiceProvider = new SPDarServiceProvider(contentDatabase, jobState);
		DarTaskManager taskManager = new DarTaskManager(darServiceProvider);
		while (!flag && (jobState == null || !jobState.ShouldStop))
		{
			flag = SPRunDarTasksUtil.RunDarTasks(taskManager, DarTaskCategory.Urgent, ((SPPersistedObject)this).Name, base.MaxRunTime, startTime, jobState);
			num++;
		}
		ULS.SendTraceTag(9281795u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[DarProcessingMuxJob] Dar task processing multiplexer job has finished. Time Spent: {0}. Task processed: {1:n0}.", DateTime.UtcNow.Subtract(startTime).ToString(), num);
	}
}
