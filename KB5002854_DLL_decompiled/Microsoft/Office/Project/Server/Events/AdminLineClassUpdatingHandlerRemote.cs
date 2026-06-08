using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate LineClassPreUpdateEventArgs AdminLineClassUpdatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LineClassPreUpdateEventArgs e);
