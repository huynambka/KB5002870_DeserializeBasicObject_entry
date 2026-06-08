using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlBodyElement : HtmlElement, IHtmlBodyElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, IWindowEventHandlers
{
	public string ALink
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Alink);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Alink, value);
		}
	}

	public string Background
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Background);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Background, value);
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

	public string Link
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Link);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Link, value);
		}
	}

	public string Text
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Text);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Text, value);
		}
	}

	public string VLink
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Vlink);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Vlink, value);
		}
	}

	public event DomEventHandler Printed
	{
		add
		{
			AddEventListener(EventNames.AfterPrint, value);
		}
		remove
		{
			RemoveEventListener(EventNames.AfterPrint, value);
		}
	}

	public event DomEventHandler Printing
	{
		add
		{
			AddEventListener(EventNames.BeforePrint, value);
		}
		remove
		{
			RemoveEventListener(EventNames.BeforePrint, value);
		}
	}

	public event DomEventHandler Unloading
	{
		add
		{
			AddEventListener(EventNames.Unloading, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Unloading, value);
		}
	}

	public event DomEventHandler HashChanged
	{
		add
		{
			AddEventListener(EventNames.HashChange, value);
		}
		remove
		{
			RemoveEventListener(EventNames.HashChange, value);
		}
	}

	public event DomEventHandler MessageReceived
	{
		add
		{
			AddEventListener(EventNames.Message, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Message, value);
		}
	}

	public event DomEventHandler WentOffline
	{
		add
		{
			AddEventListener(EventNames.Offline, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Offline, value);
		}
	}

	public event DomEventHandler WentOnline
	{
		add
		{
			AddEventListener(EventNames.Online, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Online, value);
		}
	}

	public event DomEventHandler PageHidden
	{
		add
		{
			AddEventListener(EventNames.PageHide, value);
		}
		remove
		{
			RemoveEventListener(EventNames.PageHide, value);
		}
	}

	public event DomEventHandler PageShown
	{
		add
		{
			AddEventListener(EventNames.PageShow, value);
		}
		remove
		{
			RemoveEventListener(EventNames.PageShow, value);
		}
	}

	public event DomEventHandler PopState
	{
		add
		{
			AddEventListener(EventNames.PopState, value);
		}
		remove
		{
			RemoveEventListener(EventNames.PopState, value);
		}
	}

	public event DomEventHandler Storage
	{
		add
		{
			AddEventListener(EventNames.Storage, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Storage, value);
		}
	}

	public event DomEventHandler Unloaded
	{
		add
		{
			AddEventListener(EventNames.Unload, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Unload, value);
		}
	}

	static HtmlBodyElement()
	{
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.AfterPrint);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.BeforePrint);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.Unloading);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.HashChange);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.Message);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.Offline);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.Online);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.PageHide);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.PageShow);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.PopState);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.Storage);
		HtmlElement.RegisterEventCallback<HtmlBodyElement>(EventNames.Unload);
	}

	public HtmlBodyElement(Document owner, string prefix = null)
		: base(owner, TagNames.Body, prefix, NodeFlags.Special | NodeFlags.ImplicitelyClosed)
	{
	}
}
