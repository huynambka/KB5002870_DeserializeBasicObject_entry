using System;

namespace Microsoft.AnalysisServices.Streaming.Diagnostics;

public enum TraceLevel
{
	Unexpected,
	Monitorable,
	High,
	Medium,
	Verbose,
	[Obsolete("There is no way to set this level via Central Admin; avoid using it.")]
	VerboseEx
}
