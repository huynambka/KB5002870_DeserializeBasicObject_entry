using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingTimesheetClassChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetClassChangedEventArgs e);
