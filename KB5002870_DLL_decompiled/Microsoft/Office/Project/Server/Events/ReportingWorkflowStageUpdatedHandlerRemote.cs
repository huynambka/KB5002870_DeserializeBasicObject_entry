using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingWorkflowStageUpdatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowStageChangedEventArgs e);
