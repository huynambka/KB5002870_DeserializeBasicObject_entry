using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void NotificationsSentHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, NotificationsPostSendEventArgs e);
