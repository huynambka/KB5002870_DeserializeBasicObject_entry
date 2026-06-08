using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLKeygenElement")]
public interface IHtmlKeygenElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, IValidation
{
	[DomName("autofocus")]
	bool Autofocus { get; set; }

	[DomName("labels")]
	INodeList Labels { get; }

	[DomName("disabled")]
	bool IsDisabled { get; set; }

	[DomName("form")]
	IHtmlFormElement Form { get; }

	[DomName("name")]
	string Name { get; set; }

	[DomName("type")]
	string Type { get; }

	[DomName("keytype")]
	string KeyEncryption { get; set; }

	[DomName("challenge")]
	string Challenge { get; set; }
}
