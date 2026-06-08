using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLLinkElement")]
public interface IHtmlLinkElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, ILinkStyle, ILinkImport, ILoadableElement
{
	[DomName("disabled")]
	bool IsDisabled { get; set; }

	[DomName("href")]
	string Href { get; set; }

	[DomName("rel")]
	string Relation { get; set; }

	[DomName("relList")]
	ITokenList RelationList { get; }

	[DomName("media")]
	string Media { get; set; }

	[DomName("hreflang")]
	string TargetLanguage { get; set; }

	[DomName("type")]
	string Type { get; set; }

	[DomName("sizes")]
	ISettableTokenList Sizes { get; }
}
