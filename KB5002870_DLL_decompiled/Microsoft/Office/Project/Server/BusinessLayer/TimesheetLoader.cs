using System;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class TimesheetLoader
{
	protected IPlatformContext Context { get; private set; }

	protected Guid TimesheetUid { get; private set; }

	internal TimesheetLoader(IPlatformContext context, Guid timesheetUid)
	{
		Context = context;
		TimesheetUid = timesheetUid;
	}

	internal abstract Timesheet Load();
}
