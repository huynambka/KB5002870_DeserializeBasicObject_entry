namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal abstract class CellPreprocessInstruction
{
	protected int columnIndex;

	protected int rowIndex;

	public int ColumnIndex
	{
		get
		{
			return columnIndex;
		}
		set
		{
			columnIndex = value;
		}
	}

	public int RowIndex
	{
		get
		{
			return rowIndex;
		}
		set
		{
			rowIndex = value;
		}
	}

	public abstract string Key { get; }
}
