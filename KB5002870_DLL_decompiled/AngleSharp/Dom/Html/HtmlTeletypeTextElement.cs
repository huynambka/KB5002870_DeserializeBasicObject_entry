using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlTeletypeTextElement : HtmlElement
{
	public HtmlTeletypeTextElement(Document owner, string prefix = null)
		: base(owner, TagNames.Tt, prefix, NodeFlags.HtmlFormatting)
	{
	}
}
