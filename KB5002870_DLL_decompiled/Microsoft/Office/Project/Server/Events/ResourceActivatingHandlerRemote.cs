using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ResourceActivatePreEventArgs ResourceActivatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceActivatePreEventArgs e);
