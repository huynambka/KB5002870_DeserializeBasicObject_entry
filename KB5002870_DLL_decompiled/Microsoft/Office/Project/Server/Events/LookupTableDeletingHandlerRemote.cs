using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate LookupTableDeletePreEventArgs LookupTableDeletingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableDeletePreEventArgs e);
