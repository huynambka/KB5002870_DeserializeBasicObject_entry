using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlWbrElement : HtmlElement
{
	public HtmlWbrElement(Document owner, string prefix = null)
		: base(owner, TagNames.Wbr, prefix, NodeFlags.SelfClosing | NodeFlags.Special)
	{
	}
}
