using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal abstract class TransformerTabControlPanel : Panel
{
	private const string FillXnY = "ms-bitpart-filler";

	private const string WhiteBG = "ms-bitpart-color";

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (ServerUrl.CompatibilityLevel == 14)
		{
			Width = new Unit(100.0, UnitType.Percentage);
			Height = new Unit(100.0, UnitType.Percentage);
			base.Style.Add(HtmlTextWriterStyle.BackgroundColor, "white");
		}
		else
		{
			CssClass = "ms-bitpart-filler ms-bitpart-color";
		}
	}
}
