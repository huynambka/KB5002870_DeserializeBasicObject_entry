using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void CalendarDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarDeletePostEventArgs e);
