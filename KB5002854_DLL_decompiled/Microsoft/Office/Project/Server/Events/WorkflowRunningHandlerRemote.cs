using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate WorkflowRunningEventArgs WorkflowRunningHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WorkflowRunningEventArgs e);
