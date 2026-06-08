using System;

namespace Microsoft.AnalysisServices;

[Flags]
public enum DropOptions
{
	Default = 0,
	IgnoreFailures = 1,
	AlterOrDeleteDependents = 2
}
