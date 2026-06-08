using AngleSharp.Dom.Collections;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal abstract class HtmlTableCellElement : HtmlElement, IHtmlTableCellElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	private SettableTokenList _headers;

	public int Index
	{
		get
		{
			IElement parentElement = base.ParentElement;
			while (parentElement != null && !(parentElement is IHtmlTableRowElement))
			{
				parentElement = parentElement.ParentElement;
			}
			if (parentElement is HtmlTableRowElement parent)
			{
				return parent.IndexOf(this);
			}
			return -1;
		}
	}

	public HorizontalAlignment Align
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Align).ToEnum(HorizontalAlignment.Left);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Align, value.ToString());
		}
	}

	public VerticalAlignment VAlign
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Valign).ToEnum(VerticalAlignment.Middle);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Valign, value.ToString());
		}
	}

	public string BgColor
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.BgColor);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.BgColor, value);
		}
	}

	public string Width
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Width);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Width, value);
		}
	}

	public string Height
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Height);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Height, value);
		}
	}

	public int ColumnSpan
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.ColSpan).ToInteger(0);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.ColSpan, value.ToString());
		}
	}

	public int RowSpan
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.RowSpan).ToInteger(0);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.RowSpan, value.ToString());
		}
	}

	public bool NoWrap
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.NoWrap).ToBoolean();
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.NoWrap, value.ToString());
		}
	}

	public string Abbr
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Abbr);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Abbr, value);
		}
	}

	public string Scope
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Scope);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Scope, value);
		}
	}

	public ISettableTokenList Headers
	{
		get
		{
			if (_headers == null)
			{
				_headers = new SettableTokenList(this.GetOwnAttribute(AttributeNames.Headers));
				_headers.Changed += delegate(string value)
				{
					UpdateAttribute(AttributeNames.Headers, value);
				};
			}
			return _headers;
		}
	}

	public string Axis
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Axis);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Axis, value);
		}
	}

	static HtmlTableCellElement()
	{
		Element.RegisterCallback(AttributeNames.Headers, delegate(HtmlTableCellElement element, string value)
		{
			element.TryUpdate(element._headers, value);
		});
	}

	public HtmlTableCellElement(Document owner, string name, string prefix)
		: base(owner, name, prefix, NodeFlags.Special | NodeFlags.ImplicitelyClosed | NodeFlags.Scoped)
	{
	}
}
