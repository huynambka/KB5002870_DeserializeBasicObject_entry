using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate NotificationsPreSendEventArgs NotificationsSendingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, NotificationsPreSendEventArgs e);
