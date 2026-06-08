using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ProjectActivityUpgradedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ActivityUpgradedEventArgs e);
