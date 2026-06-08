using System;
using System.Data;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectModeOffPeakPermissionSyncTimerJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public string Name => "ProjectModeOffPeakPermissionSync";

	public string DisplayName => PSResourceManager.PSI.GetString("PROJECTMODEOFFPEAKPERMISSIONSYNC_TIMERJOB_TITLE");

	public string Description => PSResourceManager.PSI.GetString("PROJECTMODEOFFPEAKPERMISSIONSYNC_TIMERJOB_DESCRIPTION");

	public bool IsReadOnlySafe => false;

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public void Execute(IPlatformContext context)
	{
		DataRow dataRow = context.Dal.Operational.Admin.PSPermSyncGetSyncConfigurations().Tables[0].Rows[0];
		if (!dataRow.IsNull("WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID") && (Guid)dataRow["WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID"] != Guid.Empty)
		{
			new PSPermissionSynchronizer(context, shouldSyncPWA: true, shouldSyncProjectSites: true, clearExistingPermissions: true, inTimerJob: true).QueueSynchronizeUsers();
		}
	}
}
