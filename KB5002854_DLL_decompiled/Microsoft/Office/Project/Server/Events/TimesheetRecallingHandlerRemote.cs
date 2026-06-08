using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate TimesheetPreRecallEventArgs TimesheetRecallingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreRecallEventArgs e);
