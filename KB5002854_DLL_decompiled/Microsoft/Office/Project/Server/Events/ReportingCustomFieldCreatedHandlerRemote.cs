using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingCustomFieldCreatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldCreatedEventArgs e);
