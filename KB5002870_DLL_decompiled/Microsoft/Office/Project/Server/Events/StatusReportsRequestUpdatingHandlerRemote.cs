using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate StatusReportsPreRequestUpdateEventArgs StatusReportsRequestUpdatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreRequestUpdateEventArgs e);
