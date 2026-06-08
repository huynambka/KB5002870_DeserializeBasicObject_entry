using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void StatusingStatusUpdatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdatePostEventArgs e);
