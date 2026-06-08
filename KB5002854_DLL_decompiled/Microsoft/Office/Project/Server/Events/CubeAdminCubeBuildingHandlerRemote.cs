using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate CubeAdminPreCubeBuildEventArgs CubeAdminCubeBuildingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPreCubeBuildEventArgs e);
