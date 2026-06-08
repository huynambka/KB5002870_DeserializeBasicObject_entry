using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate StatusingPreApplyEventArgs StatusingApplyingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusingPreApplyEventArgs e);
