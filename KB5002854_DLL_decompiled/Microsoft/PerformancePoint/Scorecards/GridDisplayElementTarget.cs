using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridDisplayElementTarget : GridDisplayElementNumber
{
	public GridDisplayElementTarget()
	{
	}

	public GridDisplayElementTarget(GridDisplayElementTarget template)
		: base(template)
	{
	}
}
