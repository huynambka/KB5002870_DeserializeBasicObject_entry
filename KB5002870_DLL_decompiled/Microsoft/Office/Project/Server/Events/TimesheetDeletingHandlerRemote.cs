using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate TimesheetPreDeleteEventArgs TimesheetDeletingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreDeleteEventArgs e);
