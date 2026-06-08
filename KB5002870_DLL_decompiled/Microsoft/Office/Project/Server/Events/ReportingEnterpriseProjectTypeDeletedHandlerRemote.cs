using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingEnterpriseProjectTypeDeletedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostEnterpriseProjectTypeChangedEventArgs e);
