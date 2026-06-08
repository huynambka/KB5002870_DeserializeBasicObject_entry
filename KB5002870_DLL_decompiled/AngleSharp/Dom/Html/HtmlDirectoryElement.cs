using AngleSharp.Attributes;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

[DomHistorical]
internal sealed class HtmlDirectoryElement : HtmlElement
{
	public HtmlDirectoryElement(Document owner, string prefix = null)
		: base(owner, TagNames.Dir, prefix, NodeFlags.Special)
	{
	}
}
