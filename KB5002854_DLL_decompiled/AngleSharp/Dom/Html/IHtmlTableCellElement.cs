using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLTableCellElement")]
public interface IHtmlTableCellElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	[DomName("colSpan")]
	int ColumnSpan { get; set; }

	[DomName("rowSpan")]
	int RowSpan { get; set; }

	[DomName("headers")]
	ISettableTokenList Headers { get; }

	[DomName("cellIndex")]
	int Index { get; }
}
