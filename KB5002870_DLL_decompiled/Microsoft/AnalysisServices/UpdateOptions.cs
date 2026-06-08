using System;

namespace Microsoft.AnalysisServices;

[Flags]
public enum UpdateOptions
{
	Default = 0,
	ExpandFull = 1,
	AlterDependents = 2
}
