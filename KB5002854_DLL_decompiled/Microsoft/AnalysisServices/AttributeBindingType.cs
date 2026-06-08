using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("F0E0FD1D-1257-4b4a-BD45-38C86D2F970C")]
public enum AttributeBindingType
{
	All,
	Key,
	Name,
	Value,
	Translation,
	UnaryOperator,
	SkippedLevels,
	CustomRollup,
	CustomRollupProperties
}
