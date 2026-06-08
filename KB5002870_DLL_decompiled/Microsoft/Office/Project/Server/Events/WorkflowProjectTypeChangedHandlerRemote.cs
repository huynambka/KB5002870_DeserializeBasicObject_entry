using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void WorkflowProjectTypeChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectTypeChangedPostEventArgs e);
