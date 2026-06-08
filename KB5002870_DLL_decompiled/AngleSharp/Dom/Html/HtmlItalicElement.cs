using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlItalicElement : HtmlElement
{
	public HtmlItalicElement(Document owner, string prefix = null)
		: base(owner, TagNames.I, prefix, NodeFlags.HtmlFormatting)
	{
	}
}
