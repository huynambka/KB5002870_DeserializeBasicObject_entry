using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLMapElement")]
public interface IHtmlMapElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	[DomName("name")]
	string Name { get; set; }

	[DomName("areas")]
	IHtmlCollection<IHtmlAreaElement> Areas { get; }

	[DomName("images")]
	IHtmlCollection<IHtmlImageElement> Images { get; }
}
