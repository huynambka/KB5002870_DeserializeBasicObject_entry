using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate StatusSubmitPreEventArgs StatusingStatusSubmitingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusSubmitPreEventArgs e);
