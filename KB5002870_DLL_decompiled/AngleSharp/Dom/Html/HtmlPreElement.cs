using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlPreElement : HtmlElement, IHtmlPreElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public HtmlPreElement(Document owner, string prefix = null)
		: base(owner, TagNames.Pre, prefix, NodeFlags.Special | NodeFlags.LineTolerance)
	{
	}
}
