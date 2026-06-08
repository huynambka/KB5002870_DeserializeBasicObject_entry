using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ProjectSyncedProjectEnterpriseEntitiesHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, SyncedProjectEnterpriseEntitiesEventArgs e);
