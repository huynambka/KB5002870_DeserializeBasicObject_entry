using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingProjectWorkspaceChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceChangedEventArgs e);
