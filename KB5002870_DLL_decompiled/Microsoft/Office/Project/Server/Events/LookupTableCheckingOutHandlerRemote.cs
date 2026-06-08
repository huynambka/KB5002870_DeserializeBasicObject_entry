using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate LookupTableCheckOutPreEventArgs LookupTableCheckingOutHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckOutPreEventArgs e);
