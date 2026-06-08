using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLStyleElement")]
public interface IHtmlStyleElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, ILinkStyle
{
	[DomName("disabled")]
	bool IsDisabled { get; set; }

	[DomName("media")]
	string Media { get; set; }

	[DomName("type")]
	string Type { get; set; }

	[DomName("scoped")]
	bool IsScoped { get; set; }
}
