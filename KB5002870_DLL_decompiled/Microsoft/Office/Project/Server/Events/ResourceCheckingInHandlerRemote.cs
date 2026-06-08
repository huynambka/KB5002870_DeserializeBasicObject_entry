using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ResourceCheckInPreEventArgs ResourceCheckingInHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckInPreEventArgs e);
