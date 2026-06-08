using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridDisplayElementScore : GridDisplayElementNumber
{
	public GridDisplayElementScore()
	{
	}

	public GridDisplayElementScore(GridDisplayElementScore template)
		: base(template)
	{
	}
}
