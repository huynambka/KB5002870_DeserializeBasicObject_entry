using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void CalendarCheckedOutHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckOutPostEventArgs e);
