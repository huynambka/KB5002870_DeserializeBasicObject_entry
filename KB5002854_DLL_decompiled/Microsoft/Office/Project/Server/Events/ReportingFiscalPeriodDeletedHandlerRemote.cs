using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingFiscalPeriodDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostFiscalPeriodDeletedEventArgs e);
