using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate RulesPreProcessEventArgs RulesProcessingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreProcessEventArgs e);
