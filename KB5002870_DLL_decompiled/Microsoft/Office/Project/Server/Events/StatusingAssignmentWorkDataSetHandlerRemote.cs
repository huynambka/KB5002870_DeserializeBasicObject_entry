using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void StatusingAssignmentWorkDataSetHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AssignmentWorkDataSetPostEventArgs e);
