using System;

namespace Microsoft.Office.Project.Server.Library;

public enum DatabaseType
{
	[Obsolete("Project databases are no longer supported in Project Online.")]
	Project,
	Content
}
