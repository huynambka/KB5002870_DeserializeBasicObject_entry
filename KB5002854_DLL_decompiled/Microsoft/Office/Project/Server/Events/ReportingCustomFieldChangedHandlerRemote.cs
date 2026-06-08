using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingCustomFieldChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldChangedEventArgs e);
