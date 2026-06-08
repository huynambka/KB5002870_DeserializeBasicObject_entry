using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingProjectWorkspaceDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceDeletedEventArgs e);
