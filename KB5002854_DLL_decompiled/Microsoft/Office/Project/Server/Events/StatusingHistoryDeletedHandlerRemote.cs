using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void StatusingHistoryDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteHistoryPostEventArgs e);
