using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void CubeAdminCubeProcessedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPostCubeProcessEventArgs e);
