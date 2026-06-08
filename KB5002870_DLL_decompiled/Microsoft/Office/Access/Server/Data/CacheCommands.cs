using System;

namespace Microsoft.Office.Access.Server.Data;

[Flags]
public enum CacheCommands
{
	RefreshData = 1,
	ApplyFilter = 2,
	ClearFilter = 4,
	ApplySort = 8
}
