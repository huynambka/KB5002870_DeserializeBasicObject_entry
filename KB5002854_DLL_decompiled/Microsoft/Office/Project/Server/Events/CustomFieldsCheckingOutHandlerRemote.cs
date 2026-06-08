using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate CustomFieldsCheckOutPreEventArgs CustomFieldsCheckingOutHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckOutPreEventArgs e);
