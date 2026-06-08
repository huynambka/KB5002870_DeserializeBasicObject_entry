using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void CustomFieldsUpdatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPostEventArgs e);
