using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlHrElement : HtmlElement, IHtmlHrElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public HtmlHrElement(Document owner, string prefix = null)
		: base(owner, TagNames.Hr, prefix, NodeFlags.SelfClosing | NodeFlags.Special)
	{
	}
}
