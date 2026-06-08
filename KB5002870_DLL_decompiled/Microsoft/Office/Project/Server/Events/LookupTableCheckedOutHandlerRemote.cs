using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void LookupTableCheckedOutHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckOutPostEventArgs e);
