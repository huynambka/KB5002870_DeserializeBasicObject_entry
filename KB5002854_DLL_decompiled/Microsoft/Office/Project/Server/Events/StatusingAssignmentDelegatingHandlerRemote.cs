using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate StatusDelegateTaskPreEventArgs StatusingAssignmentDelegatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDelegateTaskPreEventArgs e);
