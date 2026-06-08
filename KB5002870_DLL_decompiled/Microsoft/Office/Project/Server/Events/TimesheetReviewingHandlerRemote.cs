using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate TimesheetPreReviewEventArgs TimesheetReviewingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreReviewEventArgs e);
