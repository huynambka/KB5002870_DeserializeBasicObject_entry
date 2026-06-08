using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlDataElement : HtmlElement, IHtmlDataElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public string Value
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Value);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Value, value);
		}
	}

	public HtmlDataElement(Document owner, string prefix = null)
		: base(owner, TagNames.Data, prefix)
	{
	}
}
