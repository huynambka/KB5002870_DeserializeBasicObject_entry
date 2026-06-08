using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("7877D558-5378-4e1f-9624-104CA12B3607")]
public enum AggregationUsage
{
	Full,
	None,
	Unrestricted,
	Default
}
