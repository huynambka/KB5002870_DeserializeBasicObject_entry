using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void TimesheetUpdatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e);
