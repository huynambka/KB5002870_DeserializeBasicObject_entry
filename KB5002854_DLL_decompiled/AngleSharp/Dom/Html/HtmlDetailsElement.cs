using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlDetailsElement : HtmlElement, IHtmlDetailsElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public bool IsOpen
	{
		get
		{
			return this.HasOwnAttribute(AttributeNames.Open);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Open, value ? string.Empty : null);
		}
	}

	public HtmlDetailsElement(Document owner, string prefix = null)
		: base(owner, TagNames.Details, prefix, NodeFlags.Special)
	{
	}
}
