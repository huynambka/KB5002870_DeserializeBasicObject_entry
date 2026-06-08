using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ResourceCreatePreEventArgs ResourceCreatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCreatePreEventArgs e);
