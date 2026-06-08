using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate RulesPreDeleteEventArgs RulesDeletingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreDeleteEventArgs e);
