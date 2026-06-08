using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLOutputElement")]
public interface IHtmlOutputElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, IValidation
{
	[DomName("htmlFor")]
	ISettableTokenList HtmlFor { get; }

	[DomName("defaultValue")]
	string DefaultValue { get; set; }

	[DomName("value")]
	string Value { get; set; }

	[DomName("labels")]
	INodeList Labels { get; }

	[DomName("type")]
	string Type { get; }

	[DomName("form")]
	IHtmlFormElement Form { get; }

	[DomName("name")]
	string Name { get; set; }
}
