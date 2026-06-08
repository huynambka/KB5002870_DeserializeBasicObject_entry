using System;

namespace Microsoft.AnalysisServices.Turtle;

[Flags]
public enum SystemFlags
{
	None = 0,
	SystemObject = 1,
	CalcTableObject = 2
}
