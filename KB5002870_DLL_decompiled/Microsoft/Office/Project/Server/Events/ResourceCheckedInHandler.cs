using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ResourceCheckedInHandler(PSContextInfo contextInfo, ResourceCheckInPostEventArgs e);
