using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void StatusingTaskCreatedHandlerRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusCreateTaskPostEventArgs e);
