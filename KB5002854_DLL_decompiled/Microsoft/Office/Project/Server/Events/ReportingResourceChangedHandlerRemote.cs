using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingResourceChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceChangedEventArgs e);
