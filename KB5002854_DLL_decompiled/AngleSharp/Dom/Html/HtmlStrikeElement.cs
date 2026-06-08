using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlStrikeElement : HtmlElement
{
	public HtmlStrikeElement(Document owner, string prefix = null)
		: base(owner, TagNames.Strike, prefix, NodeFlags.HtmlFormatting)
	{
	}
}
