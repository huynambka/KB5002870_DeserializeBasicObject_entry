using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetLoaderForPSI : TimesheetLoader
{
	internal TimesheetLoaderForPSI(IPlatformContext context, Guid timesheetUid)
		: base(context, timesheetUid)
	{
	}

	internal override Timesheet Load()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet loading for PSI");
		try
		{
			TimesheetDataSet timesheetDataSet = base.Context.Dal.Operational.Timesheet.ReadTimesheetByTsUid(base.Context.ResId, base.TimesheetUid, base.Context.ContextInfo.UserGuid, new HashSet<Guid>(), loadingForGrid: false);
			if (timesheetDataSet == null || timesheetDataSet.Headers.Count == 0)
			{
				base.Context.Error.AddGeneralErrorTag(907413u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralItemDoesNotExist);
				return null;
			}
			TimesheetSettings timesheetSettings = new TimesheetSettings(timesheetDataSet);
			return (!timesheetSettings.AdminSettings.SingleEntryModeEnabled) ? new Timesheet(timesheetDataSet, timesheetSettings, base.Context, new TimeSheet.ViewOptions()) : new TimesheetSEM(timesheetDataSet, timesheetSettings, base.Context, new TimeSheet.ViewOptions());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
