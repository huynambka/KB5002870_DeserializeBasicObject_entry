using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ResourceCheckedOutHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckOutPostEventArgs e);
