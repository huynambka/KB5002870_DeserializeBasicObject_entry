using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[Obsolete("Project Server no longer produces this type of event.")]
public delegate void SecurityOrganizationalPermissionsUpdatingHandler(PSContextInfo contextInfo, OrganizationalPermissionsPreUpdateEventArgs e);
