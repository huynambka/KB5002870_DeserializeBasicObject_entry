using System.Globalization;
using System.Web.UI;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class HtmlConstants
{
	private static string StartTagTemplate = "<{0}>";

	private static string EndTagTemplate = "</{0}>";

	private static string StartEndTagTemplate = "<{0}/>";

	internal static string Center = "center";

	internal static string OnLoad = "onload";

	internal static string BTagStart = string.Format(CultureInfo.InvariantCulture, StartTagTemplate, new object[1] { HtmlTextWriterTag.B });

	internal static string BTagEnd = string.Format(CultureInfo.InvariantCulture, EndTagTemplate, new object[1] { HtmlTextWriterTag.B });

	internal static string BRTag = string.Format(CultureInfo.InvariantCulture, StartEndTagTemplate, new object[1] { HtmlTextWriterTag.Br });

	internal static string Div = HtmlTextWriterTag.Div.ToString();

	internal static string Span = HtmlTextWriterTag.Span.ToString();

	internal static string Img = HtmlTextWriterTag.Img.ToString();

	internal static string IFrame = HtmlTextWriterTag.Iframe.ToString();

	internal static string Id = HtmlTextWriterAttribute.Id.ToString();

	internal static string Name = HtmlTextWriterAttribute.Name.ToString();

	internal static string Align = HtmlTextWriterAttribute.Align.ToString();

	internal static string Src = HtmlTextWriterAttribute.Src.ToString();

	internal static string Width = HtmlTextWriterAttribute.Width.ToString();

	internal static string Height = HtmlTextWriterAttribute.Height.ToString();

	internal static string HRef = HtmlTextWriterAttribute.Href.ToString();

	internal static string A = HtmlTextWriterTag.A.ToString();

	internal static string Method = "method";

	internal static string Post = "post";

	internal static string Target = HtmlTextWriterAttribute.Target.ToString();

	internal static string Self = "_self";

	internal static string Html = HtmlTextWriterTag.Html.ToString();

	internal static string Head = HtmlTextWriterTag.Head.ToString();

	internal static string Body = HtmlTextWriterTag.Body.ToString();

	internal static string Form = HtmlTextWriterTag.Form.ToString();

	internal static string Action = "action";

	internal static string Input = HtmlTextWriterTag.Input.ToString();

	internal static string Value = HtmlTextWriterAttribute.Value.ToString();

	internal static string Type = HtmlTextWriterAttribute.Type.ToString();

	internal static string Sumbit = "submit";

	internal static string OnClick = HtmlTextWriterAttribute.Onclick.ToString();

	internal static string Script = HtmlTextWriterTag.Script.ToString();

	internal static string Hidden = "hidden";

	internal static string Image = "image";

	internal static string HiddenInputTemplate = "<" + Input + " " + Type + "=\"" + Hidden + "\"" + Name + "=\"{0}\"" + Value + "=\"{1}\" />";

	internal static string FrameBorder = "FrameBorder";

	internal static string Scrolling = "Scrolling";
}
