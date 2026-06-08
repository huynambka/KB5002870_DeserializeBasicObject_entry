using AngleSharp.Attributes;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

[DomHistorical]
internal sealed class HtmlBaseFontElement : HtmlElement
{
	public HtmlBaseFontElement(Document owner, string prefix = null)
		: base(owner, TagNames.BaseFont, prefix, NodeFlags.SelfClosing | NodeFlags.Special)
	{
	}
}
