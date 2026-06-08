using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlHeadElement : HtmlElement, IHtmlHeadElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public HtmlHeadElement(Document owner, string prefix = null)
		: base(owner, TagNames.Head, prefix, NodeFlags.Special)
	{
	}
}
