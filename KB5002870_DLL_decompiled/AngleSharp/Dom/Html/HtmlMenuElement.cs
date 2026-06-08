using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlMenuElement : HtmlElement, IHtmlMenuElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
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

	public string Label
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Label);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Label, value);
		}
	}

	public HtmlMenuElement(Document owner, string prefix = null)
		: base(owner, TagNames.Menu, prefix, NodeFlags.Special)
	{
	}
}
