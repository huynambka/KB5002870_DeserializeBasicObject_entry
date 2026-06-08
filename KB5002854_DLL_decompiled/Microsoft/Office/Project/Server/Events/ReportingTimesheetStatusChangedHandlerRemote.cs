using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingTimesheetStatusChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetStatusChangedEventArgs e);
