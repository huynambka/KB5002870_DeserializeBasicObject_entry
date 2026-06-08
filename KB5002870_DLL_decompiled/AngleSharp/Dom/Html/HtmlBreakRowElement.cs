using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlBreakRowElement : HtmlElement, IHtmlBreakRowElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public HtmlBreakRowElement(Document owner, string prefix = null)
		: base(owner, TagNames.Br, prefix, NodeFlags.SelfClosing | NodeFlags.Special)
	{
	}
}
