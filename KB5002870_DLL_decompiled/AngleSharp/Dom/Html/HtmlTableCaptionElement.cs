using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlTableCaptionElement : HtmlElement, IHtmlTableCaptionElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public string Align
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Align) ?? Keywords.Top;
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Align, value.ToString());
		}
	}

	public HtmlTableCaptionElement(Document owner, string prefix = null)
		: base(owner, TagNames.Caption, prefix, NodeFlags.Special | NodeFlags.Scoped)
	{
	}
}
