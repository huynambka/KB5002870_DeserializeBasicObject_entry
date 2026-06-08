using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ResourceCheckOutPreEventArgs ResourceCheckingOutHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckOutPreEventArgs e);
