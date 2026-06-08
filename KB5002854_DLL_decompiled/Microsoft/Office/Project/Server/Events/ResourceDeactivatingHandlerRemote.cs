using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ResourceDeactivatePreEventArgs ResourceDeactivatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeactivatePreEventArgs e);
