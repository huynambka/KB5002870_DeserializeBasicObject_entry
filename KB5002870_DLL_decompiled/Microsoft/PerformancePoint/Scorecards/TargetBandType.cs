using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public enum TargetBandType
{
	Normalized,
	Actual,
	CubeMeasure,
	MdxFormula
}
