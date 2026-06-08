using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void ReportingEnterpriseProjectTypeUpdatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostEnterpriseProjectTypeChangedEventArgs e);
