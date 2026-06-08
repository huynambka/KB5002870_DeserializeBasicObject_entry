using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet.ADOMDCellSet;

public class CellSetCell : ResultCell
{
	private readonly Cell cell;

	public override object Value => cell.Value;

	public override string FormattedValue => cell.FormattedValue;

	public CellSetCell(Cell cell)
	{
		this.cell = cell;
	}
}
