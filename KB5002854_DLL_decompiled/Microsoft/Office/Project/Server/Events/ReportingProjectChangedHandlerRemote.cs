using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingProjectChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectChangedEventArgs e);
