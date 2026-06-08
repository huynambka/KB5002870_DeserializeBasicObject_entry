using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.PerformancePoint.Scorecards.Extensions;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards.GridViewTransforms;

public class ComputeRollups : IGridViewTransform
{
	public string GetId()
	{
		return "ComputeRollups";
	}

	public GridViewTransformType GetTransformType()
	{
		return GridViewTransformType.PreRender;
	}

	public void Execute(GridViewData viewData, PropertyBag parameters, IGlobalCache cache)
	{
		List<GridHeaderItem> allNonLeafHeadersInTree = viewData.RootRowHeader.GetAllNonLeafHeadersInTree();
		List<GridHeaderItem> allLeafHeadersInTree = viewData.RootColumnHeader.GetAllLeafHeadersInTree();
		allNonLeafHeadersInTree.Reverse();
		foreach (GridHeaderItem item2 in allNonLeafHeadersInTree)
		{
			foreach (GridHeaderItem item3 in allLeafHeadersInTree)
			{
				List<GridHeaderItem> path = item2.GetPath();
				path.AddRange(item3.GetPath());
				GridCell gridCell = viewData.Cells[item2, item3];
				GridHeaderItem leafMostHeaderOfType = GridHeaderUtils.GetLeafMostHeaderOfType(path, ScorecardNodeTypes.KpiTarget);
				GridHeaderItem leafMostHeaderOfType2 = GridHeaderUtils.GetLeafMostHeaderOfType(path, ScorecardNodeTypes.Aggregate);
				if (leafMostHeaderOfType == null || leafMostHeaderOfType.TargetSettings == null || leafMostHeaderOfType.TargetSettings.ScoreSettings.RollupType == RollupTypes.None || leafMostHeaderOfType2 != null)
				{
					continue;
				}
				List<GridCell> list = new List<GridCell>();
				foreach (GridHeaderItem child in item2.Children)
				{
					GridCell item = viewData.Cells[child, item3];
					list.Add(item);
				}
				RepositoryLocation repositoryLocation = new RepositoryLocation();
				GridHeaderItem gridHeaderItem = GridHeaderUtils.GetLeafMostHeaderOfType(path, ScorecardNodeTypes.Kpi);
				if (gridHeaderItem == null && item2.Parent != null)
				{
					gridHeaderItem = GridHeaderUtils.GetRootMostHeaderOfType(item2.GetAllLeafHeadersInTree(), ScorecardNodeTypes.Kpi);
					if (gridHeaderItem == null)
					{
						gridHeaderItem = GridHeaderUtils.GetRootMostHeaderOfType(item3.GetAllLeafHeadersInTree(), ScorecardNodeTypes.Kpi);
					}
				}
				if (gridHeaderItem != null)
				{
					repositoryLocation = GetTargetIndicatorLocation(leafMostHeaderOfType, gridHeaderItem, cache);
				}
				if (RepositoryLocation.IsNullOrEmpty(repositoryLocation))
				{
					repositoryLocation = (RepositoryLocation.IsNullOrEmpty(item2.OverrideIndicatorLocation) ? viewData.DefaultRollupIndicatorLocation : item2.OverrideIndicatorLocation);
				}
				switch (leafMostHeaderOfType.TargetSettings.ScoreSettings.RollupType)
				{
				case RollupTypes.AverageWeighted:
					ComputeAverageWeightedRollUpCell(gridCell, viewData, cache, list, repositoryLocation, item2, leafMostHeaderOfType.TargetSettings);
					break;
				case RollupTypes.WorstChild:
					ComputeWorstChildRollUpCell(gridCell, viewData, cache, list, item2, leafMostHeaderOfType.TargetSettings);
					break;
				case RollupTypes.IndicatorCount:
					ComputeIndicatorCountRollUpCell(gridCell, viewData, cache, list, item2);
					break;
				}
				viewData.Cells[item2, item3] = gridCell;
			}
		}
	}

	private RepositoryLocation GetTargetIndicatorLocation(GridHeaderItem leafTargetHeader, GridHeaderItem leafKpiHeader, IGlobalCache cache)
	{
		RepositoryLocation result = new RepositoryLocation();
		Kpi kpi = cache.GetKpi(leafKpiHeader.LinkedKpiLocation);
		if (kpi != null)
		{
			int num = kpi.Targets.IndexOfName(leafTargetHeader.KpiTargetName);
			if (num >= 0)
			{
				Target target = kpi.Targets[num];
				result = target.IndicatorLocation;
			}
		}
		return result;
	}

	private void ComputeAverageWeightedRollUpCell(GridCell cell, GridViewData viewData, IGlobalCache cache, List<GridCell> children, RepositoryLocation rollupIndicatorLocation, GridHeaderItem rowHeader, GridTargetSettings targetSettings)
	{
		try
		{
			if (!cell.IsRollupScore || children.Count <= 0)
			{
				return;
			}
			decimal num = 0m;
			decimal num2 = 0m;
			decimal num3 = 100m;
			decimal num4 = 0m;
			bool flag = false;
			for (int i = 0; i < children.Count; i++)
			{
				GridCell gridCell = children[i];
				if (gridCell.IsValidScore)
				{
					num += gridCell.Score * gridCell.Weight;
					num2 += gridCell.Weight;
					if (gridCell.BestChildScore > num4)
					{
						num4 = gridCell.Score;
					}
					if (gridCell.WorstChildScore < num3)
					{
						num3 = gridCell.Score;
					}
					flag = true;
				}
			}
			if (flag)
			{
				decimal score = (cell.Score = num / num2);
				cell.BestChildScore = num4;
				cell.WorstChildScore = num3;
				Indicator indicator = cache.GetIndicator(rollupIndicatorLocation);
				if (indicator != null)
				{
					bool flag2 = indicator.IndicatorType == IndicatorType.Centered;
					int inBand = indicator.NumberOfBands;
					for (int j = 1; j < indicator.NumberOfBands; j++)
					{
						Banding banding = rowHeader.Banding;
						if (banding != null && banding.CustomBoundary.Count >= j)
						{
							if (cell.Score < (decimal)banding.CustomBoundary[j - 1])
							{
								inBand = j;
								break;
							}
							continue;
						}
						decimal num6 = (flag2 ? ((decimal)j * 2m / (decimal)indicator.NumberOfBands) : ((decimal)j / (decimal)indicator.NumberOfBands));
						if (cell.Score / 100m < num6)
						{
							inBand = j;
							break;
						}
					}
					BuildRollupCell(cell, viewData, targetSettings, indicator, score, inBand);
				}
				else
				{
					cell.IsValidScore = false;
				}
			}
			else
			{
				cell.IsValidScore = false;
			}
		}
		catch (ArithmeticException)
		{
			BuildErrorCell(viewData, cell);
		}
	}

	private void ComputeWorstChildRollUpCell(GridCell cell, GridViewData viewData, IGlobalCache cache, List<GridCell> childCells, GridHeaderItem rowHeader, GridTargetSettings targetSettings)
	{
		try
		{
			decimal num = decimal.MaxValue;
			RepositoryLocation repositoryLocation = new RepositoryLocation();
			int num2 = -1;
			foreach (GridCell childCell in childCells)
			{
				decimal num3 = ((childCell.WorstChildScore < childCell.Score) ? childCell.WorstChildScore : childCell.Score);
				if (childCell.IsValidScore && num3 < num)
				{
					num = num3;
					if (childCell.WorstChildScore < childCell.Score && childCell.Properties.TryGetValue("WorstDescendantIndicatorLoc", out var value) && childCell.Properties.TryGetValue("WorstDescendantInBand", out var value2))
					{
						repositoryLocation = RepositoryLocation.CreateFromString(value.ToString());
						num2 = (int)value2;
					}
					else
					{
						repositoryLocation = childCell.IndicatorLocation;
						num2 = childCell.InBand;
					}
				}
			}
			cell.Properties["WorstDescendantIndicatorLoc"] = repositoryLocation.ToString();
			cell.Properties["WorstDescendantInBand"] = num2;
			cell.WorstChildScore = num;
			if (cell.IsRollupScore)
			{
				cell.Score = num;
				cell.IndicatorLocation = repositoryLocation;
				cell.InBand = num2;
				Indicator indicator = cache.GetIndicator(repositoryLocation);
				if (indicator != null)
				{
					BuildRollupCell(cell, viewData, targetSettings, indicator, num, num2);
				}
			}
		}
		catch (ArithmeticException)
		{
			BuildErrorCell(viewData, cell);
		}
	}

	private void ComputeIndicatorCountRollUpCell(GridCell cell, GridViewData viewData, IGlobalCache cache, List<GridCell> childCells, GridHeaderItem rowHeader)
	{
		try
		{
			SortedDictionary<RepositoryLocation, SortedDictionary<int, int>> sortedDictionary = new SortedDictionary<RepositoryLocation, SortedDictionary<int, int>>();
			foreach (GridCell childCell in childCells)
			{
				if (childCell.Tag is SortedDictionary<RepositoryLocation, SortedDictionary<int, int>> sortedDictionary2)
				{
					foreach (RepositoryLocation key in sortedDictionary2.Keys)
					{
						if (sortedDictionary.ContainsKey(key))
						{
							foreach (int key2 in sortedDictionary2[key].Keys)
							{
								if (!sortedDictionary[key].ContainsKey(key2))
								{
									sortedDictionary[key].Add(key2, sortedDictionary2[key][key2]);
								}
								else
								{
									sortedDictionary[key][key2] += sortedDictionary2[key][key2];
								}
							}
						}
						else
						{
							sortedDictionary[key] = sortedDictionary2[key];
						}
					}
				}
				else if (!RepositoryLocation.IsNullOrEmpty(childCell.IndicatorLocation) && childCell.InBand > 0)
				{
					if (!sortedDictionary.ContainsKey(childCell.IndicatorLocation))
					{
						sortedDictionary[childCell.IndicatorLocation] = new SortedDictionary<int, int>();
					}
					if (!sortedDictionary[childCell.IndicatorLocation].ContainsKey(childCell.InBand))
					{
						sortedDictionary[childCell.IndicatorLocation].Add(childCell.InBand, 1);
					}
					else
					{
						sortedDictionary[childCell.IndicatorLocation][childCell.InBand]++;
					}
				}
			}
			if (!cell.IsRollupScore)
			{
				if (!sortedDictionary.TryGetValue(cell.IndicatorLocation, out var value))
				{
					value = new SortedDictionary<int, int>();
				}
				if (!value.ContainsKey(cell.InBand))
				{
					value.Add(cell.InBand, 1);
				}
				else
				{
					value[cell.InBand]++;
				}
				sortedDictionary[cell.IndicatorLocation] = value;
			}
			cell.Tag = sortedDictionary;
			if (!cell.IsRollupScore)
			{
				return;
			}
			cell.DisplayElements.Clear();
			foreach (RepositoryLocation key3 in sortedDictionary.Keys)
			{
				Indicator indicator = cache.GetIndicator(key3);
				if (indicator == null)
				{
					continue;
				}
				foreach (int key4 in sortedDictionary[key3].Keys)
				{
					string tooltipText = "";
					if (key4 >= 1 && key4 <= indicator.IndicatorBands.Count)
					{
						tooltipText = indicator.IndicatorBands[key4 - 1].ToolTip;
					}
					int num = sortedDictionary[key3][key4];
					GridDisplayElementIndicatorText gridDisplayElementIndicatorText = new GridDisplayElementIndicatorText();
					gridDisplayElementIndicatorText.Text = num.ToString(CultureInfo.CurrentCulture);
					gridDisplayElementIndicatorText.TooltipText = string.Empty;
					gridDisplayElementIndicatorText.IndicatorBand = key4;
					gridDisplayElementIndicatorText.IndicatorLocation = key3;
					GridDisplayElement item = gridDisplayElementIndicatorText;
					cell.DisplayElements.Add(item);
					item = GridDisplayElement.CreateIndicatorImageElement(key3, key4, tooltipText);
					cell.DisplayElements.Add(item);
				}
			}
		}
		catch (ArithmeticException)
		{
			BuildErrorCell(viewData, cell);
		}
	}

	private void BuildRollupCell(GridCell cell, GridViewData viewData, GridTargetSettings targetSettings, Indicator indicator, decimal score, int inBand)
	{
		List<GridDisplayElement> list = new List<GridDisplayElement>();
		new List<GridDisplayElement>(cell.DisplayElements);
		IndicatorBand indicatorBand;
		if (inBand > 0 && inBand <= indicator.IndicatorBands.Count)
		{
			indicatorBand = indicator.IndicatorBands[inBand - 1];
		}
		else
		{
			indicatorBand = indicator.NoDataIndicatorBand;
			cell.IsValidScore = false;
		}
		string toolTip = indicatorBand.ToolTip;
		if (targetSettings.CellElements != null)
		{
			for (int i = 0; i < targetSettings.CellElements.Count; i++)
			{
				switch (targetSettings.CellElements[i])
				{
				case TargetCellElements.Score:
				{
					string text = string.Format(CultureInfo.CurrentCulture, "{0:P2}", new object[1] { score / 100m });
					GridDisplayElementScore gridDisplayElementScore = new GridDisplayElementScore();
					gridDisplayElementScore.Value = score / 100m;
					gridDisplayElementScore.OverrideValue = score;
					gridDisplayElementScore.Text = text;
					gridDisplayElementScore.Status = GridCellElmentStatus.OK;
					GridDisplayElement item3 = gridDisplayElementScore;
					list.Add(item3);
					break;
				}
				case TargetCellElements.Indicator:
					if (targetSettings.IndicatorSettings.ShowImage)
					{
						GridDisplayElement item = GridDisplayElement.CreateIndicatorImageElement(indicator.Location, inBand, toolTip);
						list.Add(item);
					}
					if (targetSettings.IndicatorSettings.ShowText)
					{
						GridDisplayElementIndicatorText gridDisplayElementIndicatorText = new GridDisplayElementIndicatorText();
						gridDisplayElementIndicatorText.Text = toolTip;
						gridDisplayElementIndicatorText.IndicatorLocation = indicator.Location;
						gridDisplayElementIndicatorText.IndicatorBand = inBand;
						gridDisplayElementIndicatorText.TooltipText = toolTip;
						GridDisplayElement item2 = gridDisplayElementIndicatorText;
						list.Add(item2);
					}
					break;
				default:
					list.Add(GridDisplayElement.CreateEmptyElement(string.Empty));
					break;
				}
			}
		}
		cell.DisplayElements.Clear();
		cell.DisplayElements.AddRange(list);
		if (targetSettings.IndicatorSettings.ShowForeColor)
		{
			if (cell.FormatInfo == null)
			{
				cell.FormatInfo = new GridFormatInfo();
			}
			cell.FormatInfo.ForeColor = GridColor.FromString(indicatorBand.Color);
		}
		if (targetSettings.IndicatorSettings.ShowBackColor)
		{
			if (cell.FormatInfo == null)
			{
				cell.FormatInfo = new GridFormatInfo();
			}
			cell.FormatInfo.BackColor = GridColor.FromString(indicatorBand.BackColor);
		}
		cell.IndicatorLocation = indicator.Location;
		cell.IsValidScore = true;
	}

	private void BuildErrorCell(GridViewData viewData, GridCell cell)
	{
		if (cell == null)
		{
			return;
		}
		cell.IsValidScore = false;
		if (viewData != null)
		{
			GridDisplayElement gridDisplayElement = null;
			if (cell.DisplayElements.Count > 0)
			{
				gridDisplayElement = cell.DisplayElements[0];
				gridDisplayElement.Text = viewData.InvalidCell;
			}
			else
			{
				gridDisplayElement = GridDisplayElement.CreateErrorTextElement(viewData.InvalidCell);
			}
			cell.DisplayElements.Clear();
			cell.DisplayElements.Add(gridDisplayElement);
		}
	}
}
