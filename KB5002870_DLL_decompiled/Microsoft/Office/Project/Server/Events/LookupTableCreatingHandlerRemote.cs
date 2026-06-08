using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate LookupTablePreEventArgs LookupTableCreatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePreEventArgs e);
