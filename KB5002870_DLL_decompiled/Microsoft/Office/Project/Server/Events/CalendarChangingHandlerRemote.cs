using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate CalendarPreEventArgs CalendarChangingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPreEventArgs e);
