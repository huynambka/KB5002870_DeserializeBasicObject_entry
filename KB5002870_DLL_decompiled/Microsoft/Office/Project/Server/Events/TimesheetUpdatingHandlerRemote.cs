using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate TimesheetPreUpdateEventArgs TimesheetUpdatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreUpdateEventArgs e);
