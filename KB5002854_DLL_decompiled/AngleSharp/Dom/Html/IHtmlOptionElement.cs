using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLOptionElement")]
public interface IHtmlOptionElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	[DomName("disabled")]
	bool IsDisabled { get; set; }

	[DomName("form")]
	IHtmlFormElement Form { get; }

	[DomName("label")]
	string Label { get; set; }

	[DomName("defaultSelected")]
	bool IsDefaultSelected { get; set; }

	[DomName("selected")]
	bool IsSelected { get; set; }

	[DomName("value")]
	string Value { get; set; }

	[DomName("text")]
	string Text { get; set; }

	[DomName("index")]
	int Index { get; }
}
