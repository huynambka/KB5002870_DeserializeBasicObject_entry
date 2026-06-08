using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingUserViewChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostUserViewChangedEventArgs e);
