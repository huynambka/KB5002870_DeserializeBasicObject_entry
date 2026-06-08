using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate CustomFieldsPreEventArgs CustomFieldsCreatingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPreEventArgs e);
