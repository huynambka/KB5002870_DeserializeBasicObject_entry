using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridDisplayElementAggregation : GridDisplayElementNumber
{
	public GridDisplayElementAggregation()
	{
	}

	public GridDisplayElementAggregation(GridDisplayElementAggregation template)
		: base(template)
	{
	}
}
