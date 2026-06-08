using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ProjectSummaryPublishedHandler(PSContextInfo contextInfo, ProjectPostSummaryPublishEventArgs e);
