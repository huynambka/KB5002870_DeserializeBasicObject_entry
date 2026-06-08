using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridDisplayElementVariance : GridDisplayElementNumber
{
	public GridDisplayElementVariance()
	{
	}

	public GridDisplayElementVariance(GridDisplayElementVariance template)
		: base(template)
	{
	}
}
