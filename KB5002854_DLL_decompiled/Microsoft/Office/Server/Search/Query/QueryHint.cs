using System;

namespace Microsoft.Office.Server.Search.Query;

[Flags]
public enum QueryHint
{
	None = 0,
	OptimizeWithFullTextIndex = 1,
	OptimizeWithPropertyStore = 2,
	[Obsolete("This hint is provided only for binary backwards compatibility and is no longer applicable.")]
	PropertySelectWithInClause = 0x1000000,
	[Obsolete("This hint is provided only for binary backwards compatibility and is no longer applicable.")]
	PropertySelectWithTempTable = 0x2000000,
	UseSqlFirstJoinStrategy = 8,
	AvoidSqlOuterJoins = 0x10
}
