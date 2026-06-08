using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ProjectEntitiesDeletedHandler(PSContextInfo contextInfo, ProjectPostEntitiesDeletedEventArgs e);
