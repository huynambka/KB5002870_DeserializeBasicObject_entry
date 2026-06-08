using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLTableRowElement")]
public interface IHtmlTableRowElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	[DomName("rowIndex")]
	int Index { get; }

	[DomName("sectionRowIndex")]
	int IndexInSection { get; }

	[DomName("cells")]
	IHtmlCollection<IHtmlTableCellElement> Cells { get; }

	[DomName("insertCell")]
	IHtmlTableCellElement InsertCellAt(int index = -1);

	[DomName("deleteCell")]
	void RemoveCellAt(int index);
}
