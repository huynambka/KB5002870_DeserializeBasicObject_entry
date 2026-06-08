using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void TimesheetSubmittedHandler(PSContextInfo contextInfo, TimesheetPostEventArgs e);
