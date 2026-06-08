using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlUnknownElement : HtmlElement, IHtmlUnknownElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public HtmlUnknownElement(Document owner, string localName, string prefix = null)
		: base(owner, localName, prefix)
	{
	}
}
