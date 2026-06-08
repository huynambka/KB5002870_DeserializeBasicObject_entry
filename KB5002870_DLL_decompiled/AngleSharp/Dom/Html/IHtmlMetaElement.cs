using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLMetaElement")]
public interface IHtmlMetaElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	[DomName("name")]
	string Name { get; set; }

	[DomName("httpEquiv")]
	string HttpEquivalent { get; set; }

	[DomName("content")]
	string Content { get; set; }
}
