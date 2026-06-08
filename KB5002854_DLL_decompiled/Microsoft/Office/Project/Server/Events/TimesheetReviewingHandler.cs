using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void TimesheetReviewingHandler(PSContextInfo contextInfo, TimesheetPreReviewEventArgs e);
