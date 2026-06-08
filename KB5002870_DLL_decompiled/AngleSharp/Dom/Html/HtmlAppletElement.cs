using AngleSharp.Attributes;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

[DomHistorical]
internal sealed class HtmlAppletElement : HtmlElement
{
	public HtmlAppletElement(Document owner, string prefix = null)
		: base(owner, TagNames.Applet, prefix, NodeFlags.Special | NodeFlags.Scoped)
	{
	}
}
