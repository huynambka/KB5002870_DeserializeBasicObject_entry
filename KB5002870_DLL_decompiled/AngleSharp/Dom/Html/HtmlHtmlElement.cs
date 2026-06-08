using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlHtmlElement : HtmlElement, IHtmlHtmlElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public string Manifest
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Manifest);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Manifest, value);
		}
	}

	public HtmlHtmlElement(Document owner, string prefix = null)
		: base(owner, TagNames.Html, prefix, NodeFlags.Special | NodeFlags.ImplicitelyClosed | NodeFlags.Scoped | NodeFlags.HtmlTableSectionScoped | NodeFlags.HtmlTableScoped)
	{
	}
}
