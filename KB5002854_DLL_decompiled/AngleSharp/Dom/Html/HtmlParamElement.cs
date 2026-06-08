using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlParamElement : HtmlElement, IHtmlParamElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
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

	public string Name
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Name);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Name, value);
		}
	}

	public HtmlParamElement(Document owner, string prefix = null)
		: base(owner, TagNames.Param, prefix, NodeFlags.SelfClosing | NodeFlags.Special)
	{
	}
}
