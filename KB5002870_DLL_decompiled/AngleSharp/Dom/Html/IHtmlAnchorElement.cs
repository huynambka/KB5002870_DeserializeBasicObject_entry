using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLAnchorElement")]
public interface IHtmlAnchorElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, IUrlUtilities
{
	[DomName("target")]
	string Target { get; set; }

	[DomName("download")]
	string Download { get; set; }

	[DomName("ping")]
	ISettableTokenList Ping { get; }

	[DomName("rel")]
	string Relation { get; set; }

	[DomName("relList")]
	ITokenList RelationList { get; }

	[DomName("hreflang")]
	string TargetLanguage { get; set; }

	[DomName("type")]
	string Type { get; }

	[DomName("text")]
	string Text { get; }
}
