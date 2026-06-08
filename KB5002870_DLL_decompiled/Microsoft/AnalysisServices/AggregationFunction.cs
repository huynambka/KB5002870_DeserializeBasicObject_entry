using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("9CBD8B45-C8F6-4cd3-AAD5-17CF7675AB21")]
public enum AggregationFunction
{
	Sum,
	Count,
	Min,
	Max,
	DistinctCount,
	None,
	ByAccount,
	AverageOfChildren,
	FirstChild,
	LastChild,
	FirstNonEmpty,
	LastNonEmpty
}
