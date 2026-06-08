using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
public enum ResourceFilter
{
	AllResources,
	UsersOnly,
	[Obsolete("Not claims-compliant")]
	ActiveUsersOnly
}
