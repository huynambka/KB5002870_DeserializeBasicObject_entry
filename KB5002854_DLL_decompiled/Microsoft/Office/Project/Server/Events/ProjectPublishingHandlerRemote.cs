using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ProjectPrePublishEventArgs ProjectPublishingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPrePublishEventArgs e);
