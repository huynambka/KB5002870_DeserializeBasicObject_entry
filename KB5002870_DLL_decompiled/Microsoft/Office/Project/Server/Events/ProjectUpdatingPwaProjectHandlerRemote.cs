using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate UpdatingPwaProjectEventArgs ProjectUpdatingPwaProjectHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatingPwaProjectEventArgs e);
