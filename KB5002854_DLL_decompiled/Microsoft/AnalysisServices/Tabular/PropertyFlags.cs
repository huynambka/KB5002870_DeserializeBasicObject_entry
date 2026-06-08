using System;

namespace Microsoft.AnalysisServices.Tabular;

[Flags]
internal enum PropertyFlags
{
	None = 0,
	Ddl = 1,
	User = 2,
	ReadOnly = 4,
	DdlAndUser = 3
}
