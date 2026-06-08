using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void RulesProcessedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostProcessEventArgs e);
