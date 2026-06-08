using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void StatusingAppliedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusingPostApplyEventArgs e);
