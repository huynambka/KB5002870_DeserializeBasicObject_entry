using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ServerSqmData : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public bool IsReadOnlySafe => true;

	public string Description => PSResourceManager.Administration.GetString("timerjob_send_sqm_description");

	public string DisplayName => PSResourceManager.Administration.GetString("timerjob_send_sqm");

	public string Name => "ServerSqmData";

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	internal void SendAvgProjects(IPlatformContext context)
	{
		int value = context.Dal.Operational.Project.ReadProjectCount();
		SQM.AddToAvgDp(SQMDP.DATAID_PROJECT_COUNT_PWA_SERVER, (uint)value);
	}

	internal void SendAvgTasks(IPlatformContext context)
	{
		int value = context.Dal.Operational.Project.ReadAverageTaskCount();
		SQM.AddToAvgDp(SQMDP.DATAID_TASK_COUNT_PER_PROJECT_SERVER, (uint)value);
	}

	public void Execute(IPlatformContext context)
	{
		if (!SQM.IsSqmEnabled())
		{
			context.Error.SendTraceTag(1946466u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "SQM is not enabled for this site", context.Site.ID);
		}
		else
		{
			SendAvgProjects(context);
			SendAvgTasks(context);
		}
	}
}
