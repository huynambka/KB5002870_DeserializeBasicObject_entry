using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PermissionSyncStateCleanupJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public bool IsReadOnlySafe => false;

	public string Description => PSResourceManager.Administration.GetString("timerjob_permissionsyncstatecleanup_description");

	public string DisplayName => PSResourceManager.Administration.GetString("timerjob_permissionsyncstatecleanup_title");

	public string Name => "PermissionSyncStateCleanup";

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public void Execute(IPlatformContext context)
	{
		context.Error.SendTraceTag(17970503u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Permission Sync State Cleanup: Deleting old sync states for site {0}", context.Site.Url);
		context.Dal.Security.PSPermSyncDeleteAllOldPermissionStates();
	}
}
