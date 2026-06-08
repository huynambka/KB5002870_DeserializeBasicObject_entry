using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ProjectSummaryPublishedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostSummaryPublishEventArgs e);
