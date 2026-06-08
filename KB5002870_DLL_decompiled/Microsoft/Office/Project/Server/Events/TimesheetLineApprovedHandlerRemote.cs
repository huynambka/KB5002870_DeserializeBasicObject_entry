using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void TimesheetLineApprovedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetLinePostApproveEventArgs e);
