using System;

namespace Microsoft.AnalysisServices.Tabular;

[Flags]
internal enum RefreshTypeMask
{
	None = 0,
	Full = 1,
	ClearValues = 2,
	Calculate = 4,
	DataOnly = 8,
	Automatic = 0x10,
	Add = 0x20,
	Defragment = 0x40
}
