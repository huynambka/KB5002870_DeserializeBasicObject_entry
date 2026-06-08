using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

public static class AnalyticChartColor
{
	public static readonly Color DEFAULT_BACKCOLOR = Color.Transparent;

	public static readonly Color DEFAULT_PLOTAREABACKCOLOR = Color.Transparent;

	public static readonly Color DEFAULT_FONTCOLOR = ColorTranslator.FromHtml("#3B3B3B");

	public static Color CreateLightenedColor(Color baseColor)
	{
		Color baseColor2 = ControlPaint.LightLight(baseColor);
		return ControlPaint.Light(baseColor2, 1f);
	}
}
