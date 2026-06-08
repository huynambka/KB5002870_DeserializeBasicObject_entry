using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingTimesheetClassChangedHandler(PSContextInfo contextInfo, ReportingPostTimesheetClassChangedEventArgs e);
