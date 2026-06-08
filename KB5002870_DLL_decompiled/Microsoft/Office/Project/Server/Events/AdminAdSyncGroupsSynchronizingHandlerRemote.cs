using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate AdSyncGroupsSynchronizingEventArgs AdminAdSyncGroupsSynchronizingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupsSynchronizingEventArgs e);
