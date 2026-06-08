using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ProjectUpdatedPwaProjectHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatedPwaProjectEventArgs e);
