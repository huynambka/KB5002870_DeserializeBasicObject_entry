using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void LookupTableDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableDeletePostEventArgs e);
