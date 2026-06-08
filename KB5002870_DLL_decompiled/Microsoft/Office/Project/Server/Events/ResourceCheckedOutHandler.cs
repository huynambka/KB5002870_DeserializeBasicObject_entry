using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ResourceCheckedOutHandler(PSContextInfo contextInfo, ResourceCheckOutPostEventArgs e);
