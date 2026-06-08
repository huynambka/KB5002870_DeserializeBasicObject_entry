using System;

namespace Microsoft.AnalysisServices.Turtle;

[Flags]
public enum CompatibilitySKU
{
	None = 0,
	Box = 1,
	PbiDesktop = 2,
	All = 0xFF
}
