using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLMenuItemElement")]
public interface IHtmlMenuItemElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	[DomName("command")]
	IHtmlElement Command { get; }

	[DomName("type")]
	string Type { get; set; }

	[DomName("label")]
	string Label { get; set; }

	[DomName("icon")]
	string Icon { get; set; }

	[DomName("disabled")]
	bool IsDisabled { get; set; }

	[DomName("checked")]
	bool IsChecked { get; set; }

	[DomName("default")]
	bool IsDefault { get; set; }

	[DomName("radiogroup")]
	string RadioGroup { get; set; }
}
