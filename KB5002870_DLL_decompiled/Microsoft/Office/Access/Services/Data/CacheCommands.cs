using System;

namespace Microsoft.Office.Access.Services.Data;

[Flags]
[NumericValues]
public enum CacheCommands
{
	RefreshData = 1,
	ApplyFilter = 2,
	ClearFilter = 4,
	ApplySort = 8,
	RetrieveImage = 0x10
}
