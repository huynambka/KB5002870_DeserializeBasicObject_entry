using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingWorkflowPhaseDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowPhaseChangedEventArgs e);
