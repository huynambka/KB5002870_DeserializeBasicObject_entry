using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ResourceUpdatePreEventArgs ResourceChangingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceUpdatePreEventArgs e);
