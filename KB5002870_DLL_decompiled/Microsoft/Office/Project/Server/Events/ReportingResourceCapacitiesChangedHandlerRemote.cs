using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingResourceCapacitiesChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCapacitiesChangedEventArgs e);
