using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingFiscalPeriodChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostFiscalPeriodChangedEventArgs e);
