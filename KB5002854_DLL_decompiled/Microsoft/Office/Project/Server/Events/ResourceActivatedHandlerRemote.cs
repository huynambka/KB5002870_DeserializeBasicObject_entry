using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ResourceActivatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceActivatePostEventArgs e);
