using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLObjectElement")]
public interface IHtmlObjectElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, IValidation, ILoadableElement
{
	[DomName("data")]
	string Source { get; set; }

	[DomName("type")]
	string Type { get; set; }

	[DomName("typeMustMatch")]
	bool TypeMustMatch { get; set; }

	[DomName("name")]
	string Name { get; set; }

	[DomName("useMap")]
	string UseMap { get; set; }

	[DomName("form")]
	IHtmlFormElement Form { get; }

	[DomName("width")]
	int DisplayWidth { get; set; }

	[DomName("height")]
	int DisplayHeight { get; set; }

	[DomName("contentDocument")]
	IDocument ContentDocument { get; }

	[DomName("contentWindow")]
	IWindow ContentWindow { get; }
}
