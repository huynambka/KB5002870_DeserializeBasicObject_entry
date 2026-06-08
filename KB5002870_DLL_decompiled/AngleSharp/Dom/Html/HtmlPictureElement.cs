using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlPictureElement : HtmlElement
{
	public HtmlPictureElement(Document owner, string prefix = null)
		: base(owner, TagNames.Picture, prefix)
	{
	}
}
