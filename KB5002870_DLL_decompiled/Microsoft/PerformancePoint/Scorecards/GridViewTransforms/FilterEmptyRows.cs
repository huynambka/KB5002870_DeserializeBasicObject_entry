using System;
using System.Collections.Generic;
using Microsoft.PerformancePoint.Scorecards.Extensions;

namespace Microsoft.PerformancePoint.Scorecards.GridViewTransforms;

internal class FilterEmptyRows : IGridViewTransform
{
	public string GetId()
	{
		return "FilterEmptyRows";
	}

	public GridViewTransformType GetTransformType()
	{
		return GridViewTransformType.PreRender;
	}

	private bool IsFilterEnabledOnThisColumn(GridHeaderItem header)
	{
		if (header.TargetSettings != null)
		{
			return header.TargetSettings.FilterEmptyRows;
		}
		return false;
	}

	public void Execute(GridViewData viewData, PropertyBag parameters, IGlobalCache cache)
	{
		Scorecard scorecard = cache.GetScorecard(viewData.ScorecardLocation);
		ConfiguredView configuredView = scorecard.ConfiguredView;
		ScorecardEmptyRowsFilterMode emptyRowsFilterMode = configuredView.EmptyRowsFilterMode;
		List<GridHeaderItem> allLeafHeadersInTree = viewData.RootColumnHeader.GetAllLeafHeadersInTree();
		List<GridHeaderItem> allHeadersInTree = viewData.RootRowHeader.GetAllHeadersInTree();
		Predicate<GridHeaderItem> match = IsFilterEnabledOnThisColumn;
		new Predicate<GridHeaderItem>(IsFilterEnabledOnThisColumn);
		List<GridHeaderItem> list = allLeafHeadersInTree.FindAll(match);
		if ((list == null || list.Count == 0) && configuredView.EmptyRowsFilterMode == ScorecardEmptyRowsFilterMode.None)
		{
			return;
		}
		List<GridHeaderItem> list2 = ((emptyRowsFilterMode == ScorecardEmptyRowsFilterMode.None) ? list : allLeafHeadersInTree);
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			bool flag = true;
			int num = -1;
			if (list != null || list.Count > 0)
			{
				num = 0;
			}
			foreach (GridHeaderItem item2 in list2)
			{
				GridCell gridCell = viewData.Cells[item, item2];
				if (num > -1 && num < list.Count && list[num] == item2)
				{
					num++;
				}
				if (gridCell.IsCellEmpty)
				{
					if (item2.TargetSettings != null && item2.TargetSettings.FilterEmptyRows)
					{
						item.IsPathHidden = true;
						break;
					}
				}
				else if (emptyRowsFilterMode == ScorecardEmptyRowsFilterMode.AllValuesAreEmpty)
				{
					flag = false;
					break;
				}
			}
			if (emptyRowsFilterMode == ScorecardEmptyRowsFilterMode.AllValuesAreEmpty && flag)
			{
				item.IsPathHidden = true;
			}
			if (item.IsPathHidden || num >= list.Count || num <= -1)
			{
				continue;
			}
			for (int i = Math.Max(num - 1, 0); i < list.Count; i++)
			{
				GridHeaderItem colHeader = list[i];
				GridCell gridCell2 = viewData.Cells[item, colHeader];
				if (gridCell2.IsCellEmpty)
				{
					item.IsPathHidden = true;
					break;
				}
			}
		}
	}
}
