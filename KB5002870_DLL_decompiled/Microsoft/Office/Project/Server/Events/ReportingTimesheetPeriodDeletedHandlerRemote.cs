using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingTimesheetPeriodDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetPeriodDeletedEventArgs e);
