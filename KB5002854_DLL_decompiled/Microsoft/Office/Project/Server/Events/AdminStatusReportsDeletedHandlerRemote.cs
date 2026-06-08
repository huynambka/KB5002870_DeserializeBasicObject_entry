using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void AdminStatusReportsDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportPostDeleteEventArgs e);
