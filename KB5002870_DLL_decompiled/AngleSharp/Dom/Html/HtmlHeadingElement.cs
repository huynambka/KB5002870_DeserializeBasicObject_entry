using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlHeadingElement : HtmlElement, IHtmlHeadingElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public HtmlHeadingElement(Document owner, string name = null, string prefix = null)
		: base(owner, name ?? TagNames.H1, prefix, NodeFlags.Special)
	{
	}
}
