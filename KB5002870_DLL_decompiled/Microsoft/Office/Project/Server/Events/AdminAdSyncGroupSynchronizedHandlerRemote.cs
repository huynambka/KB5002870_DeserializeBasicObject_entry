using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void AdminAdSyncGroupSynchronizedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupSynchronizedEventArgs e);
