using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingProjectWorkspaceCreatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceCreatedEventArgs e);
