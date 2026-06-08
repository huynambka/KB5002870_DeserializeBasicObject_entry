using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLScriptElement")]
public interface IHtmlScriptElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, ILoadableElement
{
	[DomName("src")]
	string Source { get; set; }

	[DomName("async")]
	bool IsAsync { get; set; }

	[DomName("defer")]
	bool IsDeferred { get; set; }

	[DomName("type")]
	string Type { get; set; }

	[DomName("charset")]
	string CharacterSet { get; set; }

	[DomName("crossOrigin")]
	string CrossOrigin { get; set; }

	[DomName("text")]
	string Text { get; set; }
}
