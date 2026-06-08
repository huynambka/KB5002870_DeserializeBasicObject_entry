using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ProjectTypeChangingEventArgs WorkflowProjectTypeChangingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectTypeChangingEventArgs e);
