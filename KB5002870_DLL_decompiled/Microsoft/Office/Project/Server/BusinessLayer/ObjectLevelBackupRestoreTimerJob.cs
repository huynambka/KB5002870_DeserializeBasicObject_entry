using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ObjectLevelBackupRestoreTimerJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public string Name => "ObjectLevelBackupRestore";

	public string DisplayName => PSResourceManager.PSI.GetString("OBJECTLEVELBACKUPRESTORE_TIMERJOB_TITLE");

	public string Description => PSResourceManager.PSI.GetString("OBJECTLEVELBACKUPRESTORE_TIMERJOB_DESCRIPTION");

	public bool IsReadOnlySafe => false;

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public void Execute(IPlatformContext context)
	{
		Admin admin = new Admin(context);
		ULSEvent.eventULS2070.Send();
		try
		{
			ArchiveScheduleDataSet archiveScheduleDataSet = admin.ReadArchiveSchedule();
			ArchiveScheduleDataSet.ArchiveScheduleRow archiveScheduleRow = (ArchiveScheduleDataSet.ArchiveScheduleRow)archiveScheduleDataSet.Tables[0].Rows[0];
			if (archiveScheduleRow.WADMIN_PROJECTS != 0)
			{
				admin.QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.Projects);
			}
			if (archiveScheduleRow.WADMIN_ENTERPRISE_RESOURCE_POOL != 0)
			{
				admin.QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.Resources);
			}
			if (archiveScheduleRow.WADMIN_ENTERPRISE_CUSTOM_FIELDS != 0)
			{
				admin.QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.CustomFields);
			}
			if (archiveScheduleRow.WADMIN_ENTERPRISE_GLOBAL != 0)
			{
				admin.QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.EnterpriseGlobal);
			}
			if (archiveScheduleRow.WADMIN_SYSTEM_SETTINGS != 0)
			{
				admin.QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.SystemSettings);
			}
			if (archiveScheduleRow.WADMIN_CATEGORY_GROUP != 0)
			{
				admin.QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.Categories);
			}
			if (archiveScheduleRow.WADMIN_VIEW_DEFINITIONS != 0)
			{
				admin.QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode.ViewDefinitions);
			}
			ULSEvent.eventULS2071.Send();
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS2072.Send(ex.Message);
			throw;
		}
	}
}
