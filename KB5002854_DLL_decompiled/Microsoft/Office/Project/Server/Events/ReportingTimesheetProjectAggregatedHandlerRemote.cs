using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingTimesheetProjectAggregatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetProjectAggregatedEventArgs e);
