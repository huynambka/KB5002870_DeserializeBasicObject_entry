using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
public enum WebObjectDatabaseType
{
	Project = 1,
	Task,
	[PSObsolete]
	Document,
	Issue,
	Risk,
	Commitment,
	GenericSharePointListItem
}
