using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlSemanticElement : HtmlElement
{
	public HtmlSemanticElement(Document owner, string name, string prefix = null)
		: base(owner, name, prefix, NodeFlags.Special)
	{
	}
}
