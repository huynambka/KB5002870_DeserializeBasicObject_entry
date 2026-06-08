using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public enum AlertCondition
{
	Equal,
	GreaterThan,
	GreaterThanOrEqual,
	LessThan,
	LessThanOrEqual,
	NotEqual,
	IsEmpty
}
