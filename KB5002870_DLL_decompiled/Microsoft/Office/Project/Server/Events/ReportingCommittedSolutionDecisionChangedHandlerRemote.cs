using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingCommittedSolutionDecisionChangedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCommittedSolutionDecisionChangedEventArgs e);
