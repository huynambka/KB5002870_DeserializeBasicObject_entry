using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingResourceCapacityTimeRangeChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCapacityTimeRangeChangedEventArgs e);
