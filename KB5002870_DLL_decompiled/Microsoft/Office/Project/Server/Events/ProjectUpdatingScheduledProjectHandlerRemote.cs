using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate UpdatingScheduledProjectEventArgs ProjectUpdatingScheduledProjectHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatingScheduledProjectEventArgs e);
