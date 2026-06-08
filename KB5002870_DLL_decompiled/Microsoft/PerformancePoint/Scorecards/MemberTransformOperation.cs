using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public enum MemberTransformOperation
{
	Replace,
	DrillUp,
	DrillDown,
	Expand
}
