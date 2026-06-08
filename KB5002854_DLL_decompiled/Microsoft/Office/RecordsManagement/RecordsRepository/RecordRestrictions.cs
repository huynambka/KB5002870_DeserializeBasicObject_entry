using System;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

[Flags]
public enum RecordRestrictions
{
	None = 0,
	BlockDelete = 1,
	BlockEdit = 2
}
