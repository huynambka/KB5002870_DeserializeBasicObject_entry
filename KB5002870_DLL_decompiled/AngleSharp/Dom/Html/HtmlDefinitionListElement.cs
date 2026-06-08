using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlDefinitionListElement : HtmlElement
{
	public HtmlDefinitionListElement(Document owner, string prefix = null)
		: base(owner, TagNames.Dl, prefix, NodeFlags.Special)
	{
	}
}
