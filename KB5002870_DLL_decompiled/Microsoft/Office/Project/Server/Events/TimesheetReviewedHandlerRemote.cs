using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void TimesheetReviewedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e);
