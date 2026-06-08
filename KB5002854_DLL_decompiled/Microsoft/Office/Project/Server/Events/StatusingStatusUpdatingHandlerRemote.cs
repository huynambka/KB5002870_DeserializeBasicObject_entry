using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate StatusUpdatePreEventArgs StatusingStatusUpdatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdatePreEventArgs e);
