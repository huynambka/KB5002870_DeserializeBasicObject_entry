using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate TimesheetPreCreateEventArgs TimesheetCreatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreCreateEventArgs e);
