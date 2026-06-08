using System;
using System.Data;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ActiveDirectorySyncTimerJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public string Name => "ActiveDirectorySync";

	public string DisplayName => PSResourceManager.PSI.GetString("ACTIVEDIRECTORYSYNC_TIMERJOB_TITLE");

	public string Description => PSResourceManager.PSI.GetString("ACTIVEDIRECTORYSYNC_TIMERJOB_DESCRIPTION");

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public bool IsReadOnlySafe => false;

	public void Execute(IPlatformContext context)
	{
		try
		{
			DataTable dataTable = context.Dal.Operational.Admin.ReadAdSyncSettings();
			DataRow dataRow = dataTable.Rows[0];
			bool flag = !dataRow.IsNull("WADMIN_AD_ERESPOOL_TIMER_JOB_UID");
			bool flag2 = !dataRow.IsNull("WADMIN_AD_GRP_TIMER_JOB_UID");
			if (flag || flag2)
			{
				Guid jobUid = PSUtility.NewSequentialUid();
				Admin admin = new Admin(context);
				admin.QueueADSyncJob(jobUid, flag, flag2);
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS2064.Send(ex.Message);
			throw;
		}
	}
}
