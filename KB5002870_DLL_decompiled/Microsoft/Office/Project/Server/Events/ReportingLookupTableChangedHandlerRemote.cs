using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingLookupTableChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableChangedEventArgs e);
