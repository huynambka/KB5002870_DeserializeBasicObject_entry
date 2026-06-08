using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate RulesPreCreateEventArgs RulesCreatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreCreateEventArgs e);
