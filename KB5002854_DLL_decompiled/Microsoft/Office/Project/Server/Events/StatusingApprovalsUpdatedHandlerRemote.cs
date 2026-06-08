using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void StatusingApprovalsUpdatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdateApprovalsPostEventArgs e);
