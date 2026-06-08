using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingTimesheetAdjustedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetAdjustedEventArgs e);
