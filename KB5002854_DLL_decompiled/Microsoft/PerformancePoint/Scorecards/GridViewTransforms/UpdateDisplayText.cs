using System;
using System.Collections.Generic;
using Microsoft.PerformancePoint.Scorecards.Extensions;

namespace Microsoft.PerformancePoint.Scorecards.GridViewTransforms;

public class UpdateDisplayText : IGridViewTransform
{
	public string GetId()
	{
		return "UpdateDisplayText";
	}

	public GridViewTransformType GetTransformType()
	{
		return GridViewTransformType.PreQuery;
	}

	public void Execute(GridViewData viewData, PropertyBag parameters, IGlobalCache cache)
	{
		if (viewData == null)
		{
			throw new ArgumentNullException("viewData");
		}
		UpdateDisplayTextFromScorecardElements(viewData.RootRowHeader, cache);
		UpdateDisplayTextFromScorecardElements(viewData.RootColumnHeader, cache);
	}

	private static void UpdateDisplayTextFromScorecardElements(GridHeaderItem rootHeader, IGlobalCache cache)
	{
		List<GridHeaderItem> allHeadersInTree = rootHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			if (!item.UseLinkedElementDisplayText)
			{
				continue;
			}
			ScorecardNodeTypes headerType = item.HeaderType;
			if (headerType == ScorecardNodeTypes.Kpi)
			{
				Kpi kpi = cache.GetKpi(item.LinkedKpiLocation);
				if (kpi != null)
				{
					item.DisplayText = kpi.Name.Text;
				}
				else
				{
					item.DisplayText = ClientResources.GetString("MissingKpi");
				}
			}
		}
	}
}
