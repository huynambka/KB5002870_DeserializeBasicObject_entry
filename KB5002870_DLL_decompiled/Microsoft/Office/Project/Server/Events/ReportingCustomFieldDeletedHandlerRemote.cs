using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingCustomFieldDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldDeletedEventArgs e);
