using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void StatusReportsRequestCreatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostRequestCreateEventArgs e);
