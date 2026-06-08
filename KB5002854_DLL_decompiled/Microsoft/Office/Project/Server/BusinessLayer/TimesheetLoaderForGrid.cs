using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetLoaderForGrid : TimesheetLoader
{
	private TimeSheet.ViewOptions ViewOptions { get; set; }

	internal TimesheetLoaderForGrid(IPlatformContext context, Guid timesheetUid, TimeSheet.ViewOptions viewOptions)
		: base(context, timesheetUid)
	{
		ViewOptions = viewOptions ?? new TimeSheet.ViewOptions();
	}

	internal override Timesheet Load()
	{
		return Load(base.Context.Dal.Operational.Timesheet.ReadTimesheetByTsUid(base.Context.ResId, base.TimesheetUid, base.Context.ContextInfo.UserGuid, GetAddedAssignmentUids(), loadingForGrid: true));
	}

	internal Timesheet Load(TimesheetDataSet tsDs)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Timesheet loading for Grid");
		try
		{
			ProjectUsageLogging.ProjectUsageLogTag(6137046u, ULSCat.msoulscat_PS_ProjectTimesheet, base.Context, ProjectUsageLogging.Action.Load, ProjectUsageLogging.Entity.Timesheet, "TS", base.TimesheetUid, "ResUid", base.Context.ResId);
			if (tsDs == null || tsDs.Headers.Count == 0)
			{
				base.Context.Error.AddGeneralErrorTag(907414u, ULSCat.msoulscat_PS_ProjectTimesheet, "Timesheet", PSErrorID.GeneralItemDoesNotExist);
				ProjectUsageLogging.ProjectUsageFailureLogTag(6137047u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Load, ProjectUsageLogging.Entity.Timesheet, "TS", "Timesheet does not exist");
				return null;
			}
			TimesheetSettings timesheetSettings = new TimesheetSettings(tsDs);
			Timesheet loadedTimesheet;
			if (timesheetSettings.AdminSettings.SingleEntryModeEnabled)
			{
				loadedTimesheet = new TimesheetSEM(tsDs, timesheetSettings, base.Context, ViewOptions);
			}
			else
			{
				loadedTimesheet = new Timesheet(tsDs, timesheetSettings, base.Context, ViewOptions);
			}
			if (loadedTimesheet.IsTimesheetInProgress || loadedTimesheet.HasAdjusterPermission)
			{
				ViewOptions.removedLines.Apply(delegate(Guid lineUid)
				{
					loadedTimesheet.RemoveTimesheetLine(lineUid);
				});
				List<TimesheetLine> source = loadedTimesheet.AddNewLines(ViewOptions.newTasks);
				IEnumerable<Guid> enumerable = (from line in source
					where line.State != DataRowState.Detached
					select line.AssignmentUid.Value).Concat(ViewOptions.importTasks);
				ISet<Guid> userImported = enumerable.ToSet();
				bool singleEntryModeEnabled = timesheetSettings.AdminSettings.SingleEntryModeEnabled;
				if (singleEntryModeEnabled)
				{
					enumerable = enumerable.Concat(loadedTimesheet.AllLines.Select((TimesheetLine line) => line.AssignmentUid.Value));
				}
				if (singleEntryModeEnabled || enumerable.Any())
				{
					loadedTimesheet.ImportActualsAndCustomFields(enumerable, userImported);
				}
			}
			ProjectUsageLogging.ProjectUsageSuccessLogTag(6137048u, ULSCat.msoulscat_PS_ProjectTimesheet, ProjectUsageLogging.Action.Load, ProjectUsageLogging.Entity.Timesheet, "Timesheets");
			return loadedTimesheet;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private ISet<Guid> GetAddedAssignmentUids()
	{
		return ViewOptions.newTasks.Select((TimeSheet.NewTask n) => n.assnUid).ToSet();
	}
}
