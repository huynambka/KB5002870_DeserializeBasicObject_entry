using System;

namespace Microsoft.AnalysisServices;

[Flags]
public enum ScriptOptions
{
	Default = 0,
	ExcludePermissions = 1,
	ExcludePartitions = 2
}
