using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridDisplayElementActual : GridDisplayElementNumber
{
	public GridDisplayElementActual()
	{
	}

	public GridDisplayElementActual(GridDisplayElementActual template)
		: base(template)
	{
	}
}
