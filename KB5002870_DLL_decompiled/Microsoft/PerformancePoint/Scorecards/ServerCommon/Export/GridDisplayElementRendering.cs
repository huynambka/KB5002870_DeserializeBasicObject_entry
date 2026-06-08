using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[Serializable]
public abstract class GridDisplayElementRendering
{
	public int Column { get; set; }

	public int Row { get; set; }

	public CellRange Range { get; set; }
}
