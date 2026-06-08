using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlTimeElement : HtmlElement, IHtmlTimeElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public string DateTime
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Datetime);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Datetime, value);
		}
	}

	public HtmlTimeElement(Document owner, string prefix = null)
		: base(owner, TagNames.Time, prefix, NodeFlags.Special)
	{
	}
}
