using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlXmpElement : HtmlElement
{
	public HtmlXmpElement(Document owner, string prefix = null)
		: base(owner, TagNames.Xmp, prefix, NodeFlags.Special | NodeFlags.LiteralText)
	{
	}
}
