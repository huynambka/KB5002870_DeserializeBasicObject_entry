using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ApplyResourceCapacityJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public bool IsReadOnlySafe => false;

	public string Description => PSResourceManager.Administration.GetString("timerjob_resourcecapjob_description");

	public string DisplayName => PSResourceManager.Administration.GetString("timerjob_resourcecapjob_title");

	public string Name => "ApplyResourceCapacity";

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public void Execute(IPlatformContext context)
	{
		ULSEvent.eventULS2065.Send();
		try
		{
			Admin admin = new Admin(context);
			admin.QueueApplyResourceCapacityTimeRange(PSUtility.NewSequentialUid(), forceFullSync: false);
			context.Error.SendEventTag(1946465u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ApplyResourceCapacityTimeRangeJobEnd);
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS2066.Send(ex.Message);
			throw;
		}
	}
}
