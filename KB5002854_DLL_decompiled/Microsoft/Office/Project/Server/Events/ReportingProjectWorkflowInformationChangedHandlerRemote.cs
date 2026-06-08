using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingProjectWorkflowInformationChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkflowInformationChangedEventArgs e);
