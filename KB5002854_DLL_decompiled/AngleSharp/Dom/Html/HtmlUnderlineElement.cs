using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlUnderlineElement : HtmlElement
{
	public HtmlUnderlineElement(Document owner, string prefix = null)
		: base(owner, TagNames.U, prefix, NodeFlags.HtmlFormatting)
	{
	}
}
