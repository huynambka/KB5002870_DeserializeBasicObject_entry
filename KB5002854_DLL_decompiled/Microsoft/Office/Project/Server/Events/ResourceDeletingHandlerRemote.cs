using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate ResourceDeletePreEventArgs ResourceDeletingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeletePreEventArgs e);
