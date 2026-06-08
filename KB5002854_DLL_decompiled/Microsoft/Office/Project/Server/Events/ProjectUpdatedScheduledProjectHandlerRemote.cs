using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ProjectUpdatedScheduledProjectHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatedScheduledProjectEventArgs e);
