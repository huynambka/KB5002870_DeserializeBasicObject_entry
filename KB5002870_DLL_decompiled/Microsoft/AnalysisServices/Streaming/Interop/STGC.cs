using System;
using System.CodeDom.Compiler;

namespace Microsoft.AnalysisServices.Streaming.Interop;

[Flags]
[GeneratedCode("Manually generated", "1.0.0.0")]
public enum STGC
{
	Default = 0,
	Overwrite = 1,
	OnlyIfCurrent = 2,
	DangerouslyCommitMerelyToDiskCache = 4,
	Consolidate = 8
}
