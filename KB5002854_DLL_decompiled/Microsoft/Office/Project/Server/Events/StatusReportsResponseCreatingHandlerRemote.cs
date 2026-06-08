using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate StatusReportsPreResponseCreateEventArgs StatusReportsResponseCreatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreResponseCreateEventArgs e);
