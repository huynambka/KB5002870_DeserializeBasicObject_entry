using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[Serializable]
public class ColumnHeaderNode
{
	private Kpi applicableKpi;

	private CellRange childHeaderGrouping;

	private ColumnHeaderNode[] children;

	private int columnHeaderRow;

	private GridHeaderItem gridHeader;

	private CellRange range;

	private bool isPaddingAboveRowHeaderColumn;

	public Kpi ApplicableKpi
	{
		get
		{
			return applicableKpi;
		}
		set
		{
			applicableKpi = value;
		}
	}

	public CellRange ChildHeaderGrouping
	{
		get
		{
			return childHeaderGrouping;
		}
		set
		{
			childHeaderGrouping = value;
		}
	}

	public ColumnHeaderNode[] Children
	{
		get
		{
			return children;
		}
		set
		{
			children = value;
		}
	}

	public int ColumnHeaderRow
	{
		get
		{
			return columnHeaderRow;
		}
		set
		{
			columnHeaderRow = value;
		}
	}

	public GridHeaderItem GridHeader
	{
		get
		{
			return gridHeader;
		}
		set
		{
			gridHeader = value;
		}
	}

	public CellRange Range
	{
		get
		{
			return range;
		}
		set
		{
			range = value;
		}
	}

	public bool IsPaddingAboveRowHeaderColumn
	{
		get
		{
			return isPaddingAboveRowHeaderColumn;
		}
		set
		{
			isPaddingAboveRowHeaderColumn = value;
		}
	}
}
