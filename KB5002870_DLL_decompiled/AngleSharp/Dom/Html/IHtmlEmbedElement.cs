using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLEmbedElement")]
public interface IHtmlEmbedElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, ILoadableElement
{
	[DomName("src")]
	string Source { get; set; }

	[DomName("type")]
	string Type { get; set; }

	[DomName("width")]
	string DisplayWidth { get; set; }

	[DomName("height")]
	string DisplayHeight { get; set; }
}
