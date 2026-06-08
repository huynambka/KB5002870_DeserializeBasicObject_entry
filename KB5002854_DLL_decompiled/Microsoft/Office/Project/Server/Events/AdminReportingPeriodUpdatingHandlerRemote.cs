using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ReportingPeriodPreUpdateEventArgs AdminReportingPeriodUpdatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPeriodPreUpdateEventArgs e);
