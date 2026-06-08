using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ProjectSaveFailedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e);
