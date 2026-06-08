using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate CalendarCheckInPreEventArgs CalendarCheckingInHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckInPreEventArgs e);
