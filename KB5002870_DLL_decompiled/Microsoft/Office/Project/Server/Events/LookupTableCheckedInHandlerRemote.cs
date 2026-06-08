using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void LookupTableCheckedInHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckInPostEventArgs e);
