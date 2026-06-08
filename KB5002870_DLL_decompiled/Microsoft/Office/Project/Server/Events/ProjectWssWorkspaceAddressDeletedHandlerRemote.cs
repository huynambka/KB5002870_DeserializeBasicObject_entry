using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ProjectWssWorkspaceAddressDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressDeletedEventArgs e);
