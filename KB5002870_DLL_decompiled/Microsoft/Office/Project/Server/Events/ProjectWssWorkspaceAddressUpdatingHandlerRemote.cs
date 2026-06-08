using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate WssWorkspaceAddressUpdatingEventArgs ProjectWssWorkspaceAddressUpdatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressUpdatingEventArgs e);
