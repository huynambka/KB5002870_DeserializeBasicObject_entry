using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Cell : ISubordinateObject
{
	private DataTable cellsTable;

	private int cellOrdinal;

	private CellPropertyCollection cellProps;

	private DataRow cellRow;

	private CellSet cellSet;

	private int hashCode;

	private bool hashCodeCalculated;

	internal int Ordinal => cellOrdinal;

	public object Value => cellSet.Cells.GetCellValue(cellRow);

	public string FormattedValue => cellSet.Cells.GetCellFmtValue(cellRow);

	public CellPropertyCollection CellProperties
	{
		get
		{
			if (cellProps == null)
			{
				cellProps = new CellPropertyCollection(cellsTable, cellRow, this);
			}
			return cellProps;
		}
	}

	object ISubordinateObject.Parent => cellSet;

	int ISubordinateObject.Ordinal => Ordinal;

	Type ISubordinateObject.Type => typeof(Cell);

	internal Cell(DataTable cellsTable, int cellOrdinal, DataRow cellRow, CellSet cellSet)
	{
		this.cellsTable = cellsTable;
		this.cellOrdinal = cellOrdinal;
		this.cellRow = cellRow;
		this.cellSet = cellSet;
		cellProps = null;
	}

	public override int GetHashCode()
	{
		if (!hashCodeCalculated)
		{
			hashCode = AdomdUtils.GetHashCode(this);
			hashCodeCalculated = true;
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		return AdomdUtils.Equals(this, obj as ISubordinateObject);
	}

	public static bool operator ==(Cell o1, Cell o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Cell o1, Cell o2)
	{
		return !(o1 == o2);
	}
}
