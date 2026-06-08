using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void CalendarCreatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPostEventArgs e);
