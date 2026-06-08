using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate WssWorkspaceAddressDeletingEventArgs ProjectWssWorkspaceAddressDeletingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressDeletingEventArgs e);
