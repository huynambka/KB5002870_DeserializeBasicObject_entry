using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class MenuItem
{
	private MenuItemCollection _menuItems;

	private bool _enabled = true;

	private bool _visible = true;

	private bool _checked;

	private string _caption = string.Empty;

	private bool _beginSection;

	private string _menuID = string.Empty;

	private string _popupText = string.Empty;

	private string _clientEvent = string.Empty;

	private System.Web.UI.WebControls.WebParts.WebPart _webPart;

	internal string ConfirmText = string.Empty;

	private string _icon = string.Empty;

	internal bool NeedsEncoding = true;

	private EventHandler _onClick;

	private WebPartEventHandler _webPartVerbServerEvent;

	internal string ClientServerEventText
	{
		get
		{
			string empty = string.Empty;
			if (OnClick != null || WebPartVerbServerEvent != null)
			{
				string text = ClientEvent;
				string text2 = string.Empty;
				if (_webPart != null && WebPartManager.GetCurrentWebPartManager(_webPart.Page) is SPWebPartManager sPWebPartManager)
				{
					string text3 = ((_webPart.Zone != null) ? WSSProps.GetStorageKeyAsString(_webPart, sPWebPartManager?.AttachedProperties) : _webPart.UniqueID);
					text2 = _webPart.Page.ClientScript.GetPostBackEventReference(sPWebPartManager, text3 + ";" + MenuID);
				}
				if (text != string.Empty && text[text.Length - 1] != ';')
				{
					text += ";";
				}
				empty = text + text2;
			}
			else
			{
				empty = ClientEvent;
			}
			if (ConfirmText != string.Empty)
			{
				string text4 = (NeedsEncoding ? SPHttpUtility.EcmaScriptStringLiteralEncode(ConfirmText) : ConfirmText);
				empty = "if(confirm('" + text4 + "')) {" + empty + "}";
			}
			return empty;
		}
	}

	internal string PopupText
	{
		get
		{
			return _popupText;
		}
		set
		{
			NeedsEncoding = true;
			_popupText = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return _enabled;
		}
		set
		{
			_enabled = value;
		}
	}

	public bool Visible
	{
		get
		{
			return _visible;
		}
		set
		{
			_visible = value;
		}
	}

	public bool Checked
	{
		get
		{
			return _checked;
		}
		set
		{
			_checked = value;
		}
	}

	public string Caption
	{
		get
		{
			return _caption;
		}
		set
		{
			NeedsEncoding = true;
			_caption = value;
		}
	}

	public bool BeginSection
	{
		get
		{
			return _beginSection;
		}
		set
		{
			_beginSection = value;
		}
	}

	public string MenuID
	{
		get
		{
			return _menuID;
		}
		set
		{
			NeedsEncoding = true;
			_menuID = value;
		}
	}

	public string ClientEvent
	{
		get
		{
			return _clientEvent;
		}
		set
		{
			NeedsEncoding = true;
			_clientEvent = value;
		}
	}

	public EventHandler OnClick
	{
		get
		{
			return _onClick;
		}
		set
		{
			NeedsEncoding = true;
			_onClick = value;
		}
	}

	internal WebPartEventHandler WebPartVerbServerEvent
	{
		get
		{
			return _webPartVerbServerEvent;
		}
		set
		{
			NeedsEncoding = true;
			_webPartVerbServerEvent = value;
		}
	}

	public MenuItemCollection MenuItems
	{
		get
		{
			if (_menuItems == null)
			{
				_menuItems = new MenuItemCollection();
			}
			return _menuItems;
		}
	}

	public bool IsParent
	{
		get
		{
			if (_menuItems != null)
			{
				return _menuItems.Count > 0;
			}
			return false;
		}
	}

	internal string Icon
	{
		get
		{
			return _icon;
		}
		set
		{
			NeedsEncoding = true;
			_icon = value;
		}
	}

	internal MenuItem()
	{
	}

	public MenuItem(string displayText, string clientEvent)
	{
		Caption = displayText;
		ClientEvent = clientEvent;
	}

	public MenuItem(string displayText, string clientEvent, string menuID)
		: this(displayText, clientEvent)
	{
		MenuID = menuID;
	}

	public MenuItem(string displayText, string menuID, EventHandler onClick)
	{
		Caption = displayText;
		OnClick = onClick;
		MenuID = menuID;
	}

	internal void Click(object sender, EventArgs e)
	{
		if (OnClick != null)
		{
			OnClick(sender, e);
		}
		else if (WebPartVerbServerEvent != null)
		{
			WebPartVerbServerEvent(sender, e as WebPartEventArgs);
		}
	}

	internal void RenderAsPopup(HtmlTextWriter output, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		_webPart = webPart;
		if (BeginSection)
		{
			HtcMenuSeparator.RenderAsPopupStatic(output);
		}
		if (!_enabled)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", fEncode: false);
		}
		if (!_visible)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Style, "display:none", fEncode: false);
		}
		if (_checked)
		{
			output.AddAttribute("checked", "true", fEndode: false);
		}
		if (_popupText.Length != 0)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Title, NeedsEncoding ? SPHttpUtility.HtmlEncode(_popupText) : _popupText, fEncode: false);
		}
		if (MenuID.Length > 0)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Id, NeedsEncoding ? SPHttpUtility.HtmlEncode(MenuID) : MenuID, fEncode: false);
		}
		if (_icon.Length > 0)
		{
			output.AddAttribute("iconsrc", NeedsEncoding ? SPHttpUtility.HtmlUrlAttributeEncode(_icon) : _icon, fEndode: false);
		}
		if (IsParent)
		{
			HtcSubMenu.RenderPopupBeginTag(output, Caption);
			foreach (MenuItem menuItem in _menuItems)
			{
				menuItem.RenderAsPopup(output, webPart);
			}
			HtcSubMenu.RenderPopupEndTag(output);
		}
		else
		{
			output.AddAttribute("onmenuclick", NeedsEncoding ? SPHttpUtility.HtmlEncode(ClientServerEventText) : ClientServerEventText, fEndode: false);
			HtcMenuOption.RenderAsPopup(output, Caption);
		}
	}

	internal void RenderAsNavigation(HtmlTextWriter output, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		_webPart = webPart;
		if (BeginSection)
		{
			output.Write("<hr/>");
		}
		if (!_enabled)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", fEncode: false);
		}
		if (!_visible)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Style, "display:none", fEncode: false);
		}
		if (_checked)
		{
			output.AddAttribute("checked", "true", fEndode: false);
		}
		if (_popupText.Length != 0)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Title, NeedsEncoding ? SPHttpUtility.HtmlEncode(_popupText) : _popupText, fEncode: false);
		}
		string onClickText = (IsParent ? string.Empty : (NeedsEncoding ? SPHttpUtility.HtmlEncode(ClientServerEventText) : ClientServerEventText));
		SPMenuOption.RenderAsNavigation(NeedsEncoding ? SPHttpUtility.HtmlEncode(Caption) : Caption, null, onClickText, MenuID, output, needsEncoding: false);
		if (!IsParent)
		{
			return;
		}
		SPMenu.RenderNavigationBeginTag(output);
		output.Write("<ul style='margin-top:0;margin-bottom:0'>");
		foreach (MenuItem menuItem in _menuItems)
		{
			menuItem.RenderAsNavigation(output, webPart);
		}
		output.Write("</ul>");
		SPMenu.RenderNavigationEndTag(output);
	}
}
