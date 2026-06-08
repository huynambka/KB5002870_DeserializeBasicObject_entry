using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate RulesPreCopyEventArgs RulesCopyingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreCopyEventArgs e);
