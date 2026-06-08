using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate AdSyncERPSynchronizingEventArgs AdminAdSyncERPSynchronizingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncERPSynchronizingEventArgs e);
