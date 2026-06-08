using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ProjectPreEntitiesDeletingEventArgs ProjectEntitiesDeletingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEntitiesDeletingEventArgs e);
