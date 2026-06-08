using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ProjectSavedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e);
