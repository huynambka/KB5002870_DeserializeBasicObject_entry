using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface ITimesheetWork : ITimephasedWork, IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	DateTime TimesheetStart { get; }

	DateTime TimesheetEnd { get; }
}
