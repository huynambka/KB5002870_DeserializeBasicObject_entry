using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void StatusingAssignmentDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteTaskPostEventArgs e);
