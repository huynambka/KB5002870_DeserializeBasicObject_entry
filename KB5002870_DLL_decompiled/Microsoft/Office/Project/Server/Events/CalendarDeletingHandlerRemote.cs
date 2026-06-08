using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate CalendarDeletePreEventArgs CalendarDeletingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarDeletePreEventArgs e);
