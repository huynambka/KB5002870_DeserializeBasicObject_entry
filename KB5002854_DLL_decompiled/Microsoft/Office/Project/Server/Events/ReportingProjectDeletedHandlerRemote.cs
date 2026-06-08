using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingProjectDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectDeletedEventArgs e);
