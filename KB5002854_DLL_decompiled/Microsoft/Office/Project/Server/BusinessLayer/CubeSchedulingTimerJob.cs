using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CubeSchedulingTimerJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public string Name => "CubeScheduling";

	public string DisplayName => PSResourceManager.PSI.GetString("CUBESCHEDULING_TIMERJOB_TITLE");

	public string Description => PSResourceManager.PSI.GetString("CUBESCHEDULING_TIMERJOB_DESCRIPTION");

	public bool IsReadOnlySafe => false;

	public SPSchedule Schedule => SPSchedule.FromString("hourly at 0");

	public void Execute(IPlatformContext context)
	{
		try
		{
			CubeAdmin cubeAdmin = new CubeAdmin(context);
			CubeSettingsDataSet cubeSettingsDataSet = cubeAdmin.ReadOlapDatabaseSettingList();
			if (context.Error.HasErrors)
			{
				return;
			}
			foreach (CubeSettingsDataSet.CubeSettingsRow row in cubeSettingsDataSet.CubeSettings.Rows)
			{
				if (row.WADMIN_IS_DATABASE_ENABLED)
				{
					Guid wADMIN_AS_DATABASE_UID = row.WADMIN_AS_DATABASE_UID;
					cubeAdmin.BuildCube(wADMIN_AS_DATABASE_UID, bHighPriority: false);
				}
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS2067.Send(ex.Message);
			throw;
		}
	}
}
