using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate StatusReportPreDeleteEventArgs AdminStatusReportsDeletingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportPreDeleteEventArgs e);
