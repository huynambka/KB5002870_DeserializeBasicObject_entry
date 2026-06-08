using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate CustomFieldsDeletePreEventArgs CustomFieldsDeletingHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsDeletePreEventArgs e);
