using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLOListElement")]
public interface IHtmlOrderedListElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	[DomName("reversed")]
	bool IsReversed { get; set; }

	[DomName("start")]
	int Start { get; set; }

	[DomName("type")]
	string Type { get; set; }
}
