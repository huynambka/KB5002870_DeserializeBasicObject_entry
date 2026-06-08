using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate CalendarPreEventArgs CalendarCreatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPreEventArgs e);
