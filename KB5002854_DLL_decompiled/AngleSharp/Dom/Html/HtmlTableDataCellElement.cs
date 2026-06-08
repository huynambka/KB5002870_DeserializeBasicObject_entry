using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlTableDataCellElement : HtmlTableCellElement, IHtmlTableDataCellElement, IHtmlTableCellElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public HtmlTableDataCellElement(Document owner, string prefix = null)
		: base(owner, TagNames.Td, prefix)
	{
	}
}
