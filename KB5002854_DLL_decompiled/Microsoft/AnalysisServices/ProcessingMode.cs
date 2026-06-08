using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("FAB438CF-3D70-450e-85C5-10B4ABC07D6D")]
public enum ProcessingMode
{
	Regular,
	LazyAggregations
}
