using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate AdSyncGroupSynchronizingEventArgs AdminAdSyncGroupSynchronizingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupSynchronizingEventArgs e);
