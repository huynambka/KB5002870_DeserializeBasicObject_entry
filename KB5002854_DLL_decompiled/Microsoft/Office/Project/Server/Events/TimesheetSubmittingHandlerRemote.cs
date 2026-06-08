using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate TimesheetPreSubmitEventArgs TimesheetSubmittingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreSubmitEventArgs e);
