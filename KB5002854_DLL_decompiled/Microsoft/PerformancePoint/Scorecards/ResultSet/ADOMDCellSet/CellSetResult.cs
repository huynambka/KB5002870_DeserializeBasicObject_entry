using System.Collections.ObjectModel;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet.ADOMDCellSet;

public class CellSetResult : IResultSet
{
	private readonly CellSet cellset;

	private Collection<ResultAxis> axes;

	public Collection<ResultAxis> Axes
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			if (axes != null)
			{
				return axes;
			}
			axes = new Collection<ResultAxis>();
			Enumerator enumerator = cellset.Axes.GetEnumerator();
			while (((Enumerator)(ref enumerator)).MoveNext())
			{
				Axis current = ((Enumerator)(ref enumerator)).Current;
				axes.Add(new CellSetAxis(current));
			}
			if (cellset.FilterAxis != (Axis)null)
			{
				axes.Add(new CellSetAxis(cellset.FilterAxis, isFilterAxis: true));
			}
			return axes;
		}
	}

	public ResultCellCollection Cells => new CellSetCellCollection(cellset.Cells);

	public CellSetResult(CellSet result)
	{
		cellset = result;
	}
}
