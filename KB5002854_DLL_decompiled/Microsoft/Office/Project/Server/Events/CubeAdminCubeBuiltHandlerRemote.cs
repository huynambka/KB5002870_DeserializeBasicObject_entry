using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void CubeAdminCubeBuiltHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPostCubeBuildEventArgs e);
