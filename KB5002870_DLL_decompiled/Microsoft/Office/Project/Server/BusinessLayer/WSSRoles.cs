using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Flags]
internal enum WSSRoles
{
	Reader = 1,
	TeamMember = 2,
	ProjectManager = 4,
	Administrator = 8
}
