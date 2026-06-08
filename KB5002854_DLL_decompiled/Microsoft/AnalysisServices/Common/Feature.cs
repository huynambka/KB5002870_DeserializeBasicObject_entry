using System;

namespace Microsoft.AnalysisServices.Common;

[Flags]
internal enum Feature
{
	NONE = 0,
	CALC_TABLES = 1,
	ALL = 2
}
