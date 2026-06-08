using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate LookupTableCheckInPreEventArgs LookupTableCheckingInHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckInPreEventArgs e);
