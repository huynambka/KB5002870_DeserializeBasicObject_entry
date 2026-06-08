using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void AdminAdSyncERPSynchronizedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncERPSynchronizedEventArgs e);
