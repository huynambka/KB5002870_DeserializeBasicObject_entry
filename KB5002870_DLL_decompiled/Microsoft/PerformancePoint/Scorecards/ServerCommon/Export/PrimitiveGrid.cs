using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[Serializable]
public class PrimitiveGrid
{
	private readonly List<GridCellRendering> cells;

	private ColumnHeaderNode[] columnHeaders;

	private CellRange[] gridHeaders;

	private RowHeader[] rowHeaders;

	private string sheetName;

	private string titleOfParts;

	public List<GridCellRendering> Cells => cells;

	public ColumnHeaderNode[] ColumnHeaders
	{
		get
		{
			return columnHeaders;
		}
		set
		{
			columnHeaders = value;
		}
	}

	public CellRange[] GridHeaders
	{
		get
		{
			return gridHeaders;
		}
		set
		{
			gridHeaders = value;
		}
	}

	public RowHeader[] RowHeaders
	{
		get
		{
			return rowHeaders;
		}
		set
		{
			rowHeaders = value;
		}
	}

	public string SheetName
	{
		get
		{
			return sheetName;
		}
		set
		{
			sheetName = value;
		}
	}

	public string TitleOfParts
	{
		get
		{
			return titleOfParts;
		}
		set
		{
			titleOfParts = value;
		}
	}

	public PrimitiveGrid()
	{
		cells = new List<GridCellRendering>();
	}

	public PrimitiveGrid(List<GridCellRendering> list)
	{
		cells = list;
	}
}
