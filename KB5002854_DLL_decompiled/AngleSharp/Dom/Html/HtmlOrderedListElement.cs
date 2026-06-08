using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlOrderedListElement : HtmlElement, IHtmlOrderedListElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public bool IsReversed
	{
		get
		{
			return this.HasOwnAttribute(AttributeNames.Reversed);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Reversed, value ? string.Empty : null);
		}
	}

	public int Start
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Start).ToInteger(1);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Start, value.ToString());
		}
	}

	public string Type
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Type);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Type, value);
		}
	}

	public HtmlOrderedListElement(Document owner, string prefix = null)
		: base(owner, TagNames.Ol, prefix, NodeFlags.Special | NodeFlags.HtmlListScoped)
	{
	}
}
