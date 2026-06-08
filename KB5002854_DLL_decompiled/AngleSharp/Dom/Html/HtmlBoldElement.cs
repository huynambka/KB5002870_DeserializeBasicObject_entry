using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlBoldElement : HtmlElement
{
	public HtmlBoldElement(Document owner, string prefix = null)
		: base(owner, TagNames.B, prefix, NodeFlags.HtmlFormatting)
	{
	}
}
