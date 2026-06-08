using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public enum QueryTransformMembersType
{
	Hierarchize,
	Parents,
	Ancestors,
	AscendantsIntersect
}
