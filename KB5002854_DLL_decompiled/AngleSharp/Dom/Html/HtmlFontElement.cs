using AngleSharp.Attributes;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

[DomHistorical]
internal sealed class HtmlFontElement : HtmlElement
{
	public HtmlFontElement(Document owner, string prefix = null)
		: base(owner, TagNames.Font, prefix, NodeFlags.HtmlFormatting)
	{
	}
}
