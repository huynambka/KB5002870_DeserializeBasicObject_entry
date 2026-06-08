using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ResourceCreatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCreatePostEventArgs e);
