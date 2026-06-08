using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public static class PlaceholderHider
{
	public const string PH_Main = "PlaceHolderMain";

	public const string PH_PageTitle = "PlaceHolderPageTitle";

	public const string PH_AdditionalHeader = "PlaceHolderAdditionalPageHead";

	public static void HideSuperfluousPlaceholders(ControlCollection controlCollection, List<string> nonSuperfluousPlaceholders)
	{
		foreach (Control item in controlCollection)
		{
			if (item.HasControls())
			{
				HideSuperfluousPlaceholders(item.Controls, nonSuperfluousPlaceholders);
			}
			if (item is ContentPlaceHolder)
			{
				item.Visible = nonSuperfluousPlaceholders.Contains(item.ID);
			}
		}
	}
}
