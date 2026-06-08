using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlEmphasizeElement : HtmlElement
{
	public HtmlEmphasizeElement(Document owner, string prefix = null)
		: base(owner, TagNames.Em, prefix, NodeFlags.HtmlFormatting)
	{
	}
}
