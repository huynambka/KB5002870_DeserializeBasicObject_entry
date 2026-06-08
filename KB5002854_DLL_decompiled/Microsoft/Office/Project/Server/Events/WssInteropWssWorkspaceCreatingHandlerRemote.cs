using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate WssWorkspaceCreatingEventArgs WssInteropWssWorkspaceCreatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceCreatingEventArgs e);
