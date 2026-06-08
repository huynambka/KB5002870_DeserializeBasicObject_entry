using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate StatusReportsPreRequestCreateEventArgs StatusReportsRequestCreatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreRequestCreateEventArgs e);
