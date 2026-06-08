using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.Access.Services.Host;

namespace Microsoft.Office.Access.Services.MossHost.UI;

public sealed class DynamicCss : LiteralControl
{
	protected override void Render(HtmlTextWriter writer)
	{
		writer.Indent = 0;
		writer.Write("\n<link rel=\"stylesheet\" type=\"text/css\" href=\"" + GetCssUrl() + "\"></link>");
		base.Render(writer);
	}

	private static string GetCssUrl()
	{
		SafeSPWeb web = Microsoft.Office.Access.Services.Host.MossHost.GetContextSite().Web;
		string text = web.Url;
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		string text2 = text + web.LayoutsFolder + "/defaultcss.ashx";
		return text2 + "?ctag=" + web.ClientTag.ToString(CultureInfo.InvariantCulture);
	}
}
