using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingLookupTableCreatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableCreatedEventArgs e);
