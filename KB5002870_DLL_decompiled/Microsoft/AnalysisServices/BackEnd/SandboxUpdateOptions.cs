using System;

namespace Microsoft.AnalysisServices.BackEnd;

[Flags]
public enum SandboxUpdateOptions
{
	Default = 0,
	DeferredUpdate = 1
}
