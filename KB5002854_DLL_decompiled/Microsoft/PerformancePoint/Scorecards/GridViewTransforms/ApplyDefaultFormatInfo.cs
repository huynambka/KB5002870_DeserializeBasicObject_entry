using System.Collections.Generic;
using Microsoft.PerformancePoint.Scorecards.Extensions;

namespace Microsoft.PerformancePoint.Scorecards.GridViewTransforms;

internal class ApplyDefaultFormatInfo : IGridViewTransform
{
	public string GetId()
	{
		return "ApplyDefaultFormatInfo";
	}

	public GridViewTransformType GetTransformType()
	{
		return GridViewTransformType.PreQuery;
	}

	public void Execute(GridViewData viewData, PropertyBag parameters, IGlobalCache cache)
	{
		ApplyDefaultFormats(viewData.RootRowHeader, viewData.RootColumnHeader);
	}

	public static void ApplyDefaultFormats(GridHeaderItem rootRowHeader, GridHeaderItem rootColumnHeader)
	{
		List<GridHeaderItem> allHeadersInTree = rootRowHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			switch (item.HeaderType)
			{
			case ScorecardNodeTypes.Kpi:
				SetScorecardHeaderFormat(item);
				break;
			case ScorecardNodeTypes.KpiActual:
			case ScorecardNodeTypes.KpiTarget:
				SetScorecardMeasureHeaderFormat(item);
				break;
			case ScorecardNodeTypes.Member:
				SetMeasureHeaderFormat(item);
				break;
			}
		}
		List<GridHeaderItem> allHeadersInTree2 = rootColumnHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item2 in allHeadersInTree2)
		{
			SetColumnHeaderFormat(item2);
		}
	}

	private static void SetScorecardHeaderFormat(GridHeaderItem header)
	{
		header.HeaderFormatInfo = new GridFormatInfo();
		header.HeaderFormatInfo.BackColor = new GridColor(byte.MaxValue, 170, 221, byte.MaxValue);
		header.CellFormatInfo = new GridFormatInfo();
		header.CellFormatInfo.ForeColor = new GridColor(byte.MaxValue, 0, 0, 0);
		header.CellFormatInfo.BackColor = new GridColor(byte.MaxValue, 170, 221, byte.MaxValue);
		header.CellFormatInfo.HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Right;
	}

	private static void SetScorecardMeasureHeaderFormat(GridHeaderItem header)
	{
		header.HeaderFormatInfo = new GridFormatInfo();
		header.HeaderFormatInfo.BackColor = new GridColor(byte.MaxValue, 187, 204, byte.MaxValue);
		header.CellFormatInfo = new GridFormatInfo();
		header.CellFormatInfo.ForeColor = new GridColor(byte.MaxValue, 0, 0, 0);
		header.CellFormatInfo.BackColor = new GridColor(byte.MaxValue, 187, 204, byte.MaxValue);
		header.CellFormatInfo.HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Right;
	}

	private static void SetMeasureHeaderFormat(GridHeaderItem header)
	{
		header.HeaderFormatInfo = new GridFormatInfo();
		header.HeaderFormatInfo.BackColor = new GridColor(byte.MaxValue, 204, 238, byte.MaxValue);
		header.CellFormatInfo = new GridFormatInfo();
		header.CellFormatInfo.ForeColor = new GridColor(byte.MaxValue, 0, 0, 0);
		header.CellFormatInfo.BackColor = new GridColor(byte.MaxValue, 204, 238, byte.MaxValue);
		header.CellFormatInfo.HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Right;
	}

	private static void SetColumnHeaderFormat(GridHeaderItem header)
	{
		header.HeaderFormatInfo = new GridFormatInfo();
		header.HeaderFormatInfo.ForeColor = new GridColor(byte.MaxValue, 0, 0, 0);
		header.HeaderFormatInfo.BackColor = new GridColor(byte.MaxValue, 238, 238, byte.MaxValue);
		header.HeaderFormatInfo.HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Center;
		header.HeaderFormatInfo.VerticalAlignment = GridFormatInfo.VerticalAlignments.Middle;
	}
}
