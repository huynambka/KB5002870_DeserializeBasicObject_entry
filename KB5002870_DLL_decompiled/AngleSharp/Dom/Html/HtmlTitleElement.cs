using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlTitleElement : HtmlElement, IHtmlTitleElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public string Text
	{
		get
		{
			return TextContent;
		}
		set
		{
			TextContent = value;
		}
	}

	public HtmlTitleElement(Document owner, string prefix = null)
		: base(owner, TagNames.Title, prefix, NodeFlags.Special)
	{
	}
}
