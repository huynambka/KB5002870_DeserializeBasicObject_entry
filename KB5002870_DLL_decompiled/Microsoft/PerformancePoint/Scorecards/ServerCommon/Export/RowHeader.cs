using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[Serializable]
public class RowHeader
{
	private Kpi applicableKpi;

	private CellRange range;

	private int row;

	private int rowLevel;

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

	public int Row
	{
		get
		{
			return row;
		}
		set
		{
			row = value;
		}
	}

	public int RowLevel
	{
		get
		{
			return rowLevel;
		}
		set
		{
			rowLevel = value;
		}
	}
}
