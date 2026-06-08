using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlRubyElement : HtmlElement
{
	public HtmlRubyElement(Document owner, string prefix = null)
		: base(owner, TagNames.Ruby, prefix)
	{
	}
}
