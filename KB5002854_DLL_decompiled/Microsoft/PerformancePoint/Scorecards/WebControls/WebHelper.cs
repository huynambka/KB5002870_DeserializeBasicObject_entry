using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public static class WebHelper
{
	public const string NavigateContextKey = "F775B8BE98A540C2AB08B34D53460E4B";

	public const int DefaultChartImageHeight = 480;

	public const int DefaultChartImageWidth = 640;

	public static string FixPath(string path)
	{
		if (path == null)
		{
			path = string.Empty;
		}
		else if (path.Length > 0 && !path.EndsWith("/", StringComparison.Ordinal))
		{
			path += "/";
		}
		return path;
	}

	public static string EscapeJSChars(string value)
	{
		if (value != null)
		{
			value = value.Replace("\\", "\\\\");
			value = value.Replace("\"", "\\\"");
			value = value.Replace("'", "\\'");
		}
		return value;
	}

	public static Panel CreateErrorPanel(string errorMessage)
	{
		string text = ((ServerUrl.CompatibilityLevel != 14) ? ("<div class='ms-error'>" + errorMessage + "</div>") : ("<TABLE class='ms-pgerr' cellPadding='0' border='0'><TR><TD class='bsm-error'>" + errorMessage + "</TD></TR></TABLE>"));
		Panel panel = new Panel();
		panel.Controls.Add(new LiteralControl(text));
		return panel;
	}
}
