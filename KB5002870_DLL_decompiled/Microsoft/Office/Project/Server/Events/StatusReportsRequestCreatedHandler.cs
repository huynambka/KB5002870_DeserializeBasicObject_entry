using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public delegate void StatusReportsRequestCreatedHandler(PSContextInfo contextInfo, StatusReportsPostRequestCreateEventArgs e);
