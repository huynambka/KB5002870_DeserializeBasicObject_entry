using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLLabelElement")]
public interface IHtmlLabelElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	[DomName("form")]
	IHtmlFormElement Form { get; }

	[DomName("htmlFor")]
	string HtmlFor { get; set; }

	[DomName("control")]
	IHtmlElement Control { get; }
}
