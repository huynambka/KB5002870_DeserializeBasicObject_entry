using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

internal class LegacyCellFormatUpgrader
{
	private GridColor scorecardForeColor = new GridColor(byte.MaxValue, 0, 0, 0);

	private GridColor scorecardBackColor = new GridColor(byte.MaxValue, 218, 218, 218);

	private GridColor objectiveForeColor = new GridColor(byte.MaxValue, 0, 0, 0);

	private GridColor objectiveBackColor = new GridColor(byte.MaxValue, 229, 229, 229);

	private GridColor kpiForeColor = new GridColor(byte.MaxValue, 0, 0, 0);

	private GridColor kpiBackColor = new GridColor(byte.MaxValue, 242, 242, 242);

	private GridColor kpiMeasureForeColor = new GridColor(byte.MaxValue, 0, 0, 0);

	private GridColor kpiMeasureBackColor = new GridColor(byte.MaxValue, 112, 213, byte.MaxValue);

	private GridColor memberForeColor = new GridColor(byte.MaxValue, 0, 0, 0);

	private GridColor memberBackColor = new GridColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public GridColor ScorecardForeColor
	{
		get
		{
			return scorecardForeColor;
		}
		set
		{
			scorecardForeColor = value;
		}
	}

	public GridColor ScorecardBackColor
	{
		get
		{
			return scorecardBackColor;
		}
		set
		{
			scorecardBackColor = value;
		}
	}

	public GridColor ObjectiveForeColor
	{
		get
		{
			return objectiveForeColor;
		}
		set
		{
			objectiveForeColor = value;
		}
	}

	public GridColor ObjectiveBackColor
	{
		get
		{
			return objectiveBackColor;
		}
		set
		{
			objectiveBackColor = value;
		}
	}

	public GridColor KpiForeColor
	{
		get
		{
			return kpiForeColor;
		}
		set
		{
			kpiForeColor = value;
		}
	}

	public GridColor KpiBackColor
	{
		get
		{
			return kpiBackColor;
		}
		set
		{
			kpiBackColor = value;
		}
	}

	public GridColor KpiMeasureForeColor
	{
		get
		{
			return kpiMeasureForeColor;
		}
		set
		{
			kpiMeasureForeColor = value;
		}
	}

	public GridColor KpiMeasureBackColor
	{
		get
		{
			return kpiMeasureBackColor;
		}
		set
		{
			kpiMeasureBackColor = value;
		}
	}

	public GridColor MemberForeColor
	{
		get
		{
			return memberForeColor;
		}
		set
		{
			memberForeColor = value;
		}
	}

	public GridColor MemberBackColor
	{
		get
		{
			return memberBackColor;
		}
		set
		{
			memberBackColor = value;
		}
	}

	public void ApplyColorSettings(GridHeaderItem rootRowHeader)
	{
		List<GridHeaderItem> allHeadersInTree = rootRowHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			switch (item.HeaderType)
			{
			case ScorecardNodeTypes.Kpi:
				SetHeaderFormat(item, kpiForeColor, kpiBackColor);
				break;
			case ScorecardNodeTypes.KpiActual:
			case ScorecardNodeTypes.KpiTarget:
				SetHeaderFormat(item, kpiMeasureForeColor, kpiMeasureBackColor);
				break;
			case ScorecardNodeTypes.Member:
				SetHeaderFormat(item, memberForeColor, memberBackColor);
				break;
			default:
				SetHeaderFormat(item, memberForeColor, memberBackColor);
				break;
			}
		}
	}

	private static void SetHeaderFormat(GridHeaderItem header, GridColor foreColor, GridColor backColor)
	{
		header.HeaderFormatInfo = new GridFormatInfo();
		header.HeaderFormatInfo.ForeColor = new GridColor(foreColor);
		header.HeaderFormatInfo.BackColor = new GridColor(backColor);
		header.HeaderFormatInfo.VerticalAlignment = GridFormatInfo.VerticalAlignments.Middle;
		header.HeaderFormatInfo.HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Left;
		header.CellFormatInfo = new GridFormatInfo();
		header.CellFormatInfo.ForeColor = new GridColor(foreColor);
		header.CellFormatInfo.BackColor = new GridColor(backColor);
		header.CellFormatInfo.VerticalAlignment = GridFormatInfo.VerticalAlignments.Middle;
		header.CellFormatInfo.HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Right;
	}
}
