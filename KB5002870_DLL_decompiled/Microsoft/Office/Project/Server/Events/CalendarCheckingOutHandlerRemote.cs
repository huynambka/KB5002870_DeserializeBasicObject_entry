using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate CalendarCheckOutPreEventArgs CalendarCheckingOutHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckOutPreEventArgs e);
