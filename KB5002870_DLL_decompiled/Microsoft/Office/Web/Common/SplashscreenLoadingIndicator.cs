using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Web.Common;

public class SplashscreenLoadingIndicator : PlaceHolder
{
	public string LegacyIndicator { get; set; }

	public LegacyIndicatorStyle Style { get; set; }

	public OfficeWebApp AppType { get; set; }

	protected override void Render(HtmlTextWriter writer)
	{
		bool value = Config.GetValue("SpinnerSplashscreenEnabled", defaultValue: false);
		writer.AddAttribute("role", "presentation");
		writer.AddAttribute("align", "absmiddle");
		if (value)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "BootSpinner");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
		}
		else if (AppType == OfficeWebApp.Excel)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "load_splash");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
		}
		else if (AppType == OfficeWebApp.PowerPoint)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, (Style == LegacyIndicatorStyle.white) ? "load_splashwhite" : "load_splash");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
		}
		else
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Src, LegacyIndicator);
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
		}
		writer.RenderEndTag();
	}
}
