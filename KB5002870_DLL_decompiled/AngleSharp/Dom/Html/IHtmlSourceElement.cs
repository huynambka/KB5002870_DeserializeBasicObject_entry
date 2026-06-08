using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLSourceElement")]
public interface IHtmlSourceElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	[DomName("src")]
	string Source { get; set; }

	[DomName("srcset")]
	string SourceSet { get; set; }

	[DomName("sizes")]
	string Sizes { get; set; }

	[DomName("type")]
	string Type { get; set; }

	[DomName("media")]
	string Media { get; set; }
}
