using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlDivElement : HtmlElement, IHtmlDivElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public HtmlDivElement(Document owner, string prefix = null)
		: base(owner, TagNames.Div, prefix, NodeFlags.Special)
	{
	}
}
