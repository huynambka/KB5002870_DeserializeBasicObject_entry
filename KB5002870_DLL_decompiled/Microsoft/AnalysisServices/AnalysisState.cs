using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("C181D26B-C32D-4d8f-9FD5-B3DA5D9BD18E")]
public enum AnalysisState
{
	Processed,
	PartiallyProcessed,
	Unprocessed
}
