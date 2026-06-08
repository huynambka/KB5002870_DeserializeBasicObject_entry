using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void StatusReportsRequestUpdatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostRequestUpdateEventArgs e);
