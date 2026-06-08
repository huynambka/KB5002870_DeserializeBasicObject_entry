using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate CustomFieldsCheckInPreEventArgs CustomFieldsCheckingInHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckInPreEventArgs e);
