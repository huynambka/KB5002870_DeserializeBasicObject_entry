using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate AssignmentWorkDataSetPreEventArgs StatusingAssignmentWorkDataSettingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AssignmentWorkDataSetPreEventArgs e);
