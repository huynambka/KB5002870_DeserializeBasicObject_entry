using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingProjectCreatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectCreatedEventArgs e);
