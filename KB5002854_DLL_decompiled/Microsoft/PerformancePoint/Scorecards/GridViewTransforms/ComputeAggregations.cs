using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.PerformancePoint.Scorecards.Extensions;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards.GridViewTransforms;

public class ComputeAggregations : IGridViewTransform
{
	public string GetId()
	{
		return "ComputeAggregations";
	}

	public GridViewTransformType GetTransformType()
	{
		return GridViewTransformType.PreRender;
	}

	public void Execute(GridViewData viewData, PropertyBag parameters, IGlobalCache cache)
	{
		List<GridHeaderItem> allHeadersInTree = viewData.RootRowHeader.GetAllHeadersInTree();
		List<GridHeaderItem> allLeafHeadersInTree = viewData.RootColumnHeader.GetAllLeafHeadersInTree();
		foreach (GridHeaderItem item in allLeafHeadersInTree)
		{
			List<GridHeaderItem> path = item.GetPath();
			GridHeaderItem leafMostHeaderOfType = GridHeaderUtils.GetLeafMostHeaderOfType(path, ScorecardNodeTypes.Aggregate);
			if (leafMostHeaderOfType == null)
			{
				continue;
			}
			foreach (GridHeaderItem item2 in allHeadersInTree)
			{
				KpiMeasure closestKpiMeasure = GetClosestKpiMeasure(item2, item, leafMostHeaderOfType, cache);
				GridCell gridCell = viewData.Cells[item2, item];
				List<GridCell> listOfSibilingCells = GetListOfSibilingCells(leafMostHeaderOfType, item, item2, viewData.Cells);
				if (listOfSibilingCells != null && listOfSibilingCells.Count > 0)
				{
					ComputeAggregatedCell(viewData, gridCell, listOfSibilingCells, closestKpiMeasure, leafMostHeaderOfType, cache);
					gridCell.PathHash = GridHeaderUtils.GetPathHash(item, item2);
					viewData.Cells[item2, item] = gridCell;
				}
			}
		}
	}

	private List<GridCell> GetListOfSibilingCells(GridHeaderItem aggregateHeader, GridHeaderItem leafColumnHeader, GridHeaderItem rowHeader, GridCellSet cells)
	{
		List<GridCell> list = new List<GridCell>();
		GridHeaderItem parent = aggregateHeader.Parent;
		if (parent == null)
		{
			return list;
		}
		int num = parent.Children.IndexOf(aggregateHeader);
		for (int i = 0; i < num; i++)
		{
			GridHeaderItem gridHeaderItem = parent.Children[i];
			if (gridHeaderItem.HeaderType == ScorecardNodeTypes.Aggregate)
			{
				continue;
			}
			List<GridHeaderItem> list2 = new List<GridHeaderItem>();
			GetLeafMostHeaderOfTypeAndName(gridHeaderItem, leafColumnHeader.HeaderType, leafColumnHeader.DisplayText, list2);
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			foreach (GridHeaderItem item in list2)
			{
				if (cells[rowHeader, item].ValueSource != ValueSources.NoValue && !cells[rowHeader, item].IsValueInError)
				{
					list.Add(cells[rowHeader, item]);
				}
			}
		}
		return list;
	}

	private void GetLeafMostHeaderOfTypeAndName(GridHeaderItem header, ScorecardNodeTypes type, string name, List<GridHeaderItem> results)
	{
		foreach (GridHeaderItem child in header.Children)
		{
			GetLeafMostHeaderOfTypeAndName(child, type, name, results);
		}
		if (header != null && header.DisplayText == name && header.HeaderType == type)
		{
			results.Add(header);
		}
	}

	private void ComputeAggregatedCell(GridViewData viewData, GridCell cell, List<GridCell> sourceCells, KpiMeasure closestKpiMeasure, GridHeaderItem leafAggregateHeader, IGlobalCache cache)
	{
		try
		{
			cell.DisplayElements.Clear();
			if (leafAggregateHeader.AggregationType == HeaderAggregationTypes.Trend)
			{
				if (sourceCells.Count <= 1)
				{
					return;
				}
				Indicator indicator = cache.GetIndicator(leafAggregateHeader.TrendIndicatorLocation);
				if (indicator != null && indicator.IndicatorBands != null && indicator.IndicatorBands.Count > 0)
				{
					decimal value = sourceCells[sourceCells.Count - 2].Value;
					decimal value2 = sourceCells[sourceCells.Count - 1].Value;
					int num = ((value2 > value) ? indicator.IndicatorBands.Count : ((value2 < value) ? 1 : ((indicator.IndicatorBands.Count + 1) / 2)));
					string text = "";
					if (num >= 1 && num <= indicator.IndicatorBands.Count)
					{
						text = indicator.IndicatorBands[num - 1].ToolTip;
						GridDisplayElement item = GridDisplayElement.CreateIndicatorImageElement(leafAggregateHeader.TrendIndicatorLocation, num, text);
						cell.DisplayElements.Add(item);
					}
				}
				return;
			}
			decimal num2 = 0m;
			GridDisplayElement gridDisplayElement = null;
			List<GridCell> list = sourceCells.FindAll(NonNullCell);
			num2 = CalculateAggregatedValue(list, leafAggregateHeader.AggregationType);
			if (closestKpiMeasure != null && closestKpiMeasure.OverrideDisplayFormat)
			{
				closestKpiMeasure.GetOverrideFormattedValue(num2);
				GridDisplayElementAggregation gridDisplayElementAggregation = new GridDisplayElementAggregation();
				gridDisplayElementAggregation.Value = num2;
				gridDisplayElementAggregation.OverrideValue = closestKpiMeasure.GetOverrideValue(num2);
				gridDisplayElementAggregation.Text = closestKpiMeasure.GetOverrideFormattedValue(num2);
				gridDisplayElementAggregation.TooltipText = string.Empty;
				gridDisplayElement = gridDisplayElementAggregation;
			}
			else
			{
				GridDisplayElementAggregation gridDisplayElementAggregation2 = new GridDisplayElementAggregation();
				gridDisplayElementAggregation2.Value = num2;
				gridDisplayElementAggregation2.OverrideValue = num2;
				gridDisplayElementAggregation2.Text = num2.ToString(CultureInfo.CurrentCulture);
				gridDisplayElementAggregation2.TooltipText = string.Empty;
				gridDisplayElement = gridDisplayElementAggregation2;
			}
			if (list.Count == 0)
			{
				gridDisplayElement.Text = null;
			}
			cell.DisplayElements.Add(gridDisplayElement);
		}
		catch (ArithmeticException)
		{
			BuildErrorCell(viewData, cell);
		}
	}

	private static KpiMeasure GetClosestKpiMeasure(GridHeaderItem rowHeader, GridHeaderItem columnHeader, GridHeaderItem aggHeader, IGlobalCache cache)
	{
		GridHeaderItem closestKpiHeader = GetClosestKpiHeader(rowHeader, aggHeader);
		if (closestKpiHeader != null)
		{
			Kpi kpi = cache.GetKpi(closestKpiHeader.LinkedKpiLocation);
			if (kpi != null)
			{
				if (columnHeader.HeaderType == ScorecardNodeTypes.KpiActual)
				{
					return kpi.Actuals.IndexOfNameSafe(columnHeader.KpiTargetName);
				}
				if (columnHeader.HeaderType == ScorecardNodeTypes.KpiTarget)
				{
					for (int i = 0; i < kpi.Targets.Count; i++)
					{
						if (columnHeader.KpiTargetName == kpi.Targets[i].Name.ToString())
						{
							return kpi.Targets[i];
						}
					}
				}
			}
		}
		return null;
	}

	private static GridHeaderItem GetClosestKpiHeader(GridHeaderItem rowHeader, GridHeaderItem leafAggHeader)
	{
		GridHeaderItem gridHeaderItem = GridHeaderUtils.GetLeafMostHeaderOfType(rowHeader.GetPath(), ScorecardNodeTypes.Kpi);
		if (gridHeaderItem == null && leafAggHeader.Parent != null)
		{
			int num = leafAggHeader.Parent.Children.IndexOf(leafAggHeader);
			for (int i = 0; i < num; i++)
			{
				GridHeaderItem header = leafAggHeader.Parent.Children[i];
				GridHeaderItem leafMostHeaderOfType = GridHeaderUtils.GetLeafMostHeaderOfType(header, ScorecardNodeTypes.Kpi);
				if (leafMostHeaderOfType != null)
				{
					gridHeaderItem = leafMostHeaderOfType;
					break;
				}
			}
		}
		return gridHeaderItem;
	}

	private void BuildErrorCell(GridViewData viewData, GridCell cell)
	{
		if (cell == null)
		{
			return;
		}
		cell.IsValueInError = true;
		if (viewData != null)
		{
			if (cell.DisplayElements.Count > 0)
			{
				cell.DisplayElements[0].Text = viewData.InvalidCell;
				cell.DisplayElements[0].Status = GridCellElmentStatus.InError;
				return;
			}
			GridDisplayElementText gridDisplayElementText = new GridDisplayElementText();
			gridDisplayElementText.Text = viewData.InvalidCell;
			gridDisplayElementText.TooltipText = string.Empty;
			gridDisplayElementText.Status = GridCellElmentStatus.InError;
			GridDisplayElement item = gridDisplayElementText;
			cell.DisplayElements.Add(item);
		}
	}

	private static bool NonNullCell(GridCell srcCell)
	{
		if (!srcCell.IsCellEmpty)
		{
			return true;
		}
		return false;
	}

	private static decimal CalculateAggregatedValue(List<GridCell> nonNullCells, HeaderAggregationTypes leafHeaderAggregationType)
	{
		if (nonNullCells == null || nonNullCells.Count == 0)
		{
			return 0m;
		}
		decimal result = 0m;
		switch (leafHeaderAggregationType)
		{
		case HeaderAggregationTypes.Sum:
		{
			decimal num4 = 0m;
			foreach (GridCell nonNullCell in nonNullCells)
			{
				num4 += nonNullCell.Value;
			}
			result = num4;
			break;
		}
		case HeaderAggregationTypes.Average:
		{
			decimal num2 = 0m;
			foreach (GridCell nonNullCell2 in nonNullCells)
			{
				num2 += nonNullCell2.Value;
			}
			result = num2 / (decimal)nonNullCells.Count;
			break;
		}
		case HeaderAggregationTypes.Min:
		{
			decimal num3 = decimal.MaxValue;
			foreach (GridCell nonNullCell3 in nonNullCells)
			{
				if (nonNullCell3.Value < num3)
				{
					num3 = nonNullCell3.Value;
				}
			}
			result = num3;
			break;
		}
		case HeaderAggregationTypes.Max:
		{
			decimal num = decimal.MinValue;
			foreach (GridCell nonNullCell4 in nonNullCells)
			{
				if (nonNullCell4.Value > num)
				{
					num = nonNullCell4.Value;
				}
			}
			result = num;
			break;
		}
		}
		return result;
	}
}
