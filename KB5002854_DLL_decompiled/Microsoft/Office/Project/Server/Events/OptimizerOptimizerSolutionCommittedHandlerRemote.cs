using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void OptimizerOptimizerSolutionCommittedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, OptimizerSolutionCommittedArgs e);
