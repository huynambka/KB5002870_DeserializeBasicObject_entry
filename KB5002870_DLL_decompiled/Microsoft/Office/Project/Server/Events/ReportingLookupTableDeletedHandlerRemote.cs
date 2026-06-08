using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingLookupTableDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableDeletedEventArgs e);
