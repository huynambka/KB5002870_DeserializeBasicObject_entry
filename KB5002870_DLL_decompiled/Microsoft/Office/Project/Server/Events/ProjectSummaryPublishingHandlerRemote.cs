using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ProjectPreSummaryPublishEventArgs ProjectSummaryPublishingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreSummaryPublishEventArgs e);
