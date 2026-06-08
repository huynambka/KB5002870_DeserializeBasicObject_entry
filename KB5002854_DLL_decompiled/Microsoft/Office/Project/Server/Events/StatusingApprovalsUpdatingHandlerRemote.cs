using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate StatusUpdateApprovalsPreEventArgs StatusingApprovalsUpdatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdateApprovalsPreEventArgs e);
