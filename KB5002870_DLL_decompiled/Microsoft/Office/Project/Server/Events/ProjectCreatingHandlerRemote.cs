using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ProjectPreEventArgs ProjectCreatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e);
