using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate SyncingProjectEnterpriseEntitiesEventArgs ProjectSyncingProjectEnterpriseEntitiesHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, SyncingProjectEnterpriseEntitiesEventArgs e);
