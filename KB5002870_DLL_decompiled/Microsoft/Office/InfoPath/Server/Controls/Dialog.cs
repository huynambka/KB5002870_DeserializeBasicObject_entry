using System.Globalization;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class Dialog
{
	internal const string DialogTableId = "__DialogTable";

	internal const string DialogTransparentId = "__DialogSemiTransparent";

	internal const string DialogContainerId = "__DialogContainer";

	internal const string DialogFocusRetainerId = "__DialogFocusRetainer";

	private const string DialogV4GreyOutTemplate = "<div id='{0}{1}' class='ms-dlgOverlay' style='height: 100%; width:100%; display: none;'>&nbsp;</div>";

	private static string DialogFragments = CreateDialogFragment();

	private static string CreateDialogFragment()
	{
		string text = "SolidWhite";
		string text2 = "\r\n\t\t\t\t<div id='{{0}}{0}' class='DialogFrame' class0='DialogFrame' class1='DialogFrame {{1}}' class2='DialogFrame {2}' style='width:100%;height:100%;'>\r\n\t\t\t\t\t{{2}}\r\n\t\t\t\t\t<table style='width:100%;height:100%;'>\r\n\t\t\t\t\t\t<tr>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t</tr>\r\n\t\t\t\t\t\t<tr>\r\n\t\t\t\t\t\t\t<td style='width:35px'></td>\r\n\t\t\t\t\t\t\t<td style='text-align:center;vertical-align:middle'>\r\n\t\t\t\t\t\t\t\t<span style='position:relative;display:inline-block'>\r\n\t\t\t\t\t\t\t\t\t<div id='{{0}}{1}' class='DialogContainer' style='position:relative;top:0px;left:0px;z-index:500;'>\r\n\t\t\t\t\t\t\t\t\t</div>\r\n\t\t\t\t\t\t\t\t</span>\r\n\t\t\t\t\t\t\t</td>\r\n\t\t\t\t\t\t\t<td style='width:35px'></td>\r\n\t\t\t\t\t\t</tr>\r\n\t\t\t\t\t\t<tr>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t\t<td></td>\r\n\t\t\t\t\t\t\t<td><input id='{{0}}{3}' autocomplete='off' style='width:0px;height:0px;border:none;padding:0;border:0;position:absolute' type='text' tabindex='-1' aria-hidden='true' /></td>\r\n\t\t\t\t\t\t</tr>\r\n\t\t\t\t\t</table>\r\n\t\t\t\t</div>";
		text2 = text2.Replace("\t", "");
		return string.Format(CultureInfo.InvariantCulture, text2, SPHttpUtility.HtmlEncode("__DialogTable"), SPHttpUtility.HtmlEncode("__DialogContainer"), SPHttpUtility.HtmlEncode(text), SPHttpUtility.HtmlEncode("__DialogFocusRetainer"));
	}

	private Dialog()
	{
	}

	internal static void Render(HtmlTextWriter writer, string formId, RenderType renderType)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "<div id='{0}{1}' class='ms-dlgOverlay' style='height: 100%; width:100%; display: none;'>&nbsp;</div>", new object[2]
		{
			formId,
			SPHttpUtility.HtmlEncode("__DialogSemiTransparent")
		});
		writer.Write(string.Format(CultureInfo.InvariantCulture, DialogFragments, new object[3]
		{
			formId,
			(renderType == RenderType.Strict) ? "TranslucentWssDialog" : "Translucent",
			(renderType == RenderType.Strict) ? text : string.Empty
		}));
	}
}
