using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("ShadowRoot")]
public interface IShadowRoot : IDocumentFragment, INode, IEventTarget, IMarkupFormattable, IParentNode, INonElementParentNode
{
	[DomName("activeElement")]
	IElement ActiveElement { get; }

	[DomName("host")]
	IElement Host { get; }

	[DomName("innerHTML")]
	string InnerHtml { get; set; }

	[DomName("styleSheets")]
	IStyleSheetList StyleSheets { get; }
}
