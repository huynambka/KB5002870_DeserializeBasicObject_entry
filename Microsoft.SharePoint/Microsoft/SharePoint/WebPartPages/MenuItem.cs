using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F18 RID: 12056
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MenuItem
	{
		// Token: 0x17009696 RID: 38550
		// (get) Token: 0x0601D255 RID: 119381 RVA: 0x009F9708 File Offset: 0x009F7908
		internal string ClientServerEventText
		{
			get
			{
				string text = string.Empty;
				if (this.OnClick != null || this.WebPartVerbServerEvent != null)
				{
					string text2 = this.ClientEvent;
					string text3 = string.Empty;
					if (this._webPart != null)
					{
						SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this._webPart.Page) as SPWebPartManager;
						if (spwebPartManager != null)
						{
							string text4 = ((this._webPart.Zone != null) ? WSSProps.GetStorageKeyAsString(this._webPart, (spwebPartManager == null) ? null : spwebPartManager.AttachedProperties) : this._webPart.UniqueID);
							text3 = this._webPart.Page.ClientScript.GetPostBackEventReference(spwebPartManager, text4 + ";" + this.MenuID);
						}
					}
					if (text2 != string.Empty && text2[text2.Length - 1] != ';')
					{
						text2 += ";";
					}
					text = text2 + text3;
				}
				else
				{
					text = this.ClientEvent;
				}
				if (this.ConfirmText != string.Empty)
				{
					string text5 = (this.NeedsEncoding ? SPHttpUtility.EcmaScriptStringLiteralEncode(this.ConfirmText) : this.ConfirmText);
					text = string.Concat(new string[] { "if(confirm('", text5, "')) {", text, "}" });
				}
				return text;
			}
		}

		// Token: 0x17009697 RID: 38551
		// (get) Token: 0x0601D256 RID: 119382 RVA: 0x009F985A File Offset: 0x009F7A5A
		// (set) Token: 0x0601D257 RID: 119383 RVA: 0x009F9862 File Offset: 0x009F7A62
		internal string PopupText
		{
			get
			{
				return this._popupText;
			}
			set
			{
				this.NeedsEncoding = true;
				this._popupText = value;
			}
		}

		// Token: 0x17009698 RID: 38552
		// (get) Token: 0x0601D258 RID: 119384 RVA: 0x009F9872 File Offset: 0x009F7A72
		// (set) Token: 0x0601D259 RID: 119385 RVA: 0x009F987A File Offset: 0x009F7A7A
		public bool Enabled
		{
			get
			{
				return this._enabled;
			}
			set
			{
				this._enabled = value;
			}
		}

		// Token: 0x17009699 RID: 38553
		// (get) Token: 0x0601D25A RID: 119386 RVA: 0x009F9883 File Offset: 0x009F7A83
		// (set) Token: 0x0601D25B RID: 119387 RVA: 0x009F988B File Offset: 0x009F7A8B
		public bool Visible
		{
			get
			{
				return this._visible;
			}
			set
			{
				this._visible = value;
			}
		}

		// Token: 0x1700969A RID: 38554
		// (get) Token: 0x0601D25C RID: 119388 RVA: 0x009F9894 File Offset: 0x009F7A94
		// (set) Token: 0x0601D25D RID: 119389 RVA: 0x009F989C File Offset: 0x009F7A9C
		public bool Checked
		{
			get
			{
				return this._checked;
			}
			set
			{
				this._checked = value;
			}
		}

		// Token: 0x1700969B RID: 38555
		// (get) Token: 0x0601D25E RID: 119390 RVA: 0x009F98A5 File Offset: 0x009F7AA5
		// (set) Token: 0x0601D25F RID: 119391 RVA: 0x009F98AD File Offset: 0x009F7AAD
		public string Caption
		{
			get
			{
				return this._caption;
			}
			set
			{
				this.NeedsEncoding = true;
				this._caption = value;
			}
		}

		// Token: 0x1700969C RID: 38556
		// (get) Token: 0x0601D260 RID: 119392 RVA: 0x009F98BD File Offset: 0x009F7ABD
		// (set) Token: 0x0601D261 RID: 119393 RVA: 0x009F98C5 File Offset: 0x009F7AC5
		public bool BeginSection
		{
			get
			{
				return this._beginSection;
			}
			set
			{
				this._beginSection = value;
			}
		}

		// Token: 0x1700969D RID: 38557
		// (get) Token: 0x0601D262 RID: 119394 RVA: 0x009F98CE File Offset: 0x009F7ACE
		// (set) Token: 0x0601D263 RID: 119395 RVA: 0x009F98D6 File Offset: 0x009F7AD6
		public string MenuID
		{
			get
			{
				return this._menuID;
			}
			set
			{
				this.NeedsEncoding = true;
				this._menuID = value;
			}
		}

		// Token: 0x1700969E RID: 38558
		// (get) Token: 0x0601D264 RID: 119396 RVA: 0x009F98E6 File Offset: 0x009F7AE6
		// (set) Token: 0x0601D265 RID: 119397 RVA: 0x009F98EE File Offset: 0x009F7AEE
		public string ClientEvent
		{
			get
			{
				return this._clientEvent;
			}
			set
			{
				this.NeedsEncoding = true;
				this._clientEvent = value;
			}
		}

		// Token: 0x1700969F RID: 38559
		// (get) Token: 0x0601D266 RID: 119398 RVA: 0x009F98FE File Offset: 0x009F7AFE
		// (set) Token: 0x0601D267 RID: 119399 RVA: 0x009F9906 File Offset: 0x009F7B06
		public EventHandler OnClick
		{
			get
			{
				return this._onClick;
			}
			set
			{
				this.NeedsEncoding = true;
				this._onClick = value;
			}
		}

		// Token: 0x170096A0 RID: 38560
		// (get) Token: 0x0601D268 RID: 119400 RVA: 0x009F9916 File Offset: 0x009F7B16
		// (set) Token: 0x0601D269 RID: 119401 RVA: 0x009F991E File Offset: 0x009F7B1E
		internal WebPartEventHandler WebPartVerbServerEvent
		{
			get
			{
				return this._webPartVerbServerEvent;
			}
			set
			{
				this.NeedsEncoding = true;
				this._webPartVerbServerEvent = value;
			}
		}

		// Token: 0x170096A1 RID: 38561
		// (get) Token: 0x0601D26A RID: 119402 RVA: 0x009F992E File Offset: 0x009F7B2E
		public MenuItemCollection MenuItems
		{
			get
			{
				if (this._menuItems == null)
				{
					this._menuItems = new MenuItemCollection();
				}
				return this._menuItems;
			}
		}

		// Token: 0x170096A2 RID: 38562
		// (get) Token: 0x0601D26B RID: 119403 RVA: 0x009F9949 File Offset: 0x009F7B49
		public bool IsParent
		{
			get
			{
				return this._menuItems != null && this._menuItems.Count > 0;
			}
		}

		// Token: 0x170096A3 RID: 38563
		// (get) Token: 0x0601D26C RID: 119404 RVA: 0x009F9963 File Offset: 0x009F7B63
		// (set) Token: 0x0601D26D RID: 119405 RVA: 0x009F996B File Offset: 0x009F7B6B
		internal string Icon
		{
			get
			{
				return this._icon;
			}
			set
			{
				this.NeedsEncoding = true;
				this._icon = value;
			}
		}

		// Token: 0x0601D26E RID: 119406 RVA: 0x009F997C File Offset: 0x009F7B7C
		internal MenuItem()
		{
		}

		// Token: 0x0601D26F RID: 119407 RVA: 0x009F99E8 File Offset: 0x009F7BE8
		public MenuItem(string displayText, string clientEvent)
		{
			this.Caption = displayText;
			this.ClientEvent = clientEvent;
		}

		// Token: 0x0601D270 RID: 119408 RVA: 0x009F9A60 File Offset: 0x009F7C60
		public MenuItem(string displayText, string clientEvent, string menuID)
			: this(displayText, clientEvent)
		{
			this.MenuID = menuID;
		}

		// Token: 0x0601D271 RID: 119409 RVA: 0x009F9A74 File Offset: 0x009F7C74
		public MenuItem(string displayText, string menuID, EventHandler onClick)
		{
			this.Caption = displayText;
			this.OnClick = onClick;
			this.MenuID = menuID;
		}

		// Token: 0x0601D272 RID: 119410 RVA: 0x009F9AF3 File Offset: 0x009F7CF3
		internal void Click(object sender, EventArgs e)
		{
			if (this.OnClick != null)
			{
				this.OnClick(sender, e);
				return;
			}
			if (this.WebPartVerbServerEvent != null)
			{
				this.WebPartVerbServerEvent(sender, e as WebPartEventArgs);
			}
		}

		// Token: 0x0601D273 RID: 119411 RVA: 0x009F9B28 File Offset: 0x009F7D28
		internal void RenderAsPopup(HtmlTextWriter output, WebPart webPart)
		{
			this._webPart = webPart;
			if (this.BeginSection)
			{
				HtcMenuSeparator.RenderAsPopupStatic(output);
			}
			if (!this._enabled)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", false);
			}
			if (!this._visible)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Style, "display:none", false);
			}
			if (this._checked)
			{
				output.AddAttribute("checked", "true", false);
			}
			if (this._popupText.Length != 0)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Title, this.NeedsEncoding ? SPHttpUtility.HtmlEncode(this._popupText) : this._popupText, false);
			}
			if (this.MenuID.Length > 0)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Id, this.NeedsEncoding ? SPHttpUtility.HtmlEncode(this.MenuID) : this.MenuID, false);
			}
			if (this._icon.Length > 0)
			{
				output.AddAttribute("iconsrc", this.NeedsEncoding ? SPHttpUtility.HtmlUrlAttributeEncode(this._icon) : this._icon, false);
			}
			if (this.IsParent)
			{
				HtcSubMenu.RenderPopupBeginTag(output, this.Caption);
				foreach (object obj in this._menuItems)
				{
					MenuItem menuItem = (MenuItem)obj;
					menuItem.RenderAsPopup(output, webPart);
				}
				HtcSubMenu.RenderPopupEndTag(output);
				return;
			}
			output.AddAttribute("onmenuclick", this.NeedsEncoding ? SPHttpUtility.HtmlEncode(this.ClientServerEventText) : this.ClientServerEventText, false);
			HtcMenuOption.RenderAsPopup(output, this.Caption);
		}

		// Token: 0x0601D274 RID: 119412 RVA: 0x009F9CC4 File Offset: 0x009F7EC4
		internal void RenderAsNavigation(HtmlTextWriter output, WebPart webPart)
		{
			this._webPart = webPart;
			if (this.BeginSection)
			{
				output.Write("<hr/>");
			}
			if (!this._enabled)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", false);
			}
			if (!this._visible)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Style, "display:none", false);
			}
			if (this._checked)
			{
				output.AddAttribute("checked", "true", false);
			}
			if (this._popupText.Length != 0)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Title, this.NeedsEncoding ? SPHttpUtility.HtmlEncode(this._popupText) : this._popupText, false);
			}
			string text = (this.IsParent ? string.Empty : (this.NeedsEncoding ? SPHttpUtility.HtmlEncode(this.ClientServerEventText) : this.ClientServerEventText));
			SPMenuOption.RenderAsNavigation(this.NeedsEncoding ? SPHttpUtility.HtmlEncode(this.Caption) : this.Caption, null, text, this.MenuID, output, false);
			if (this.IsParent)
			{
				SPMenu.RenderNavigationBeginTag(output);
				output.Write("<ul style='margin-top:0;margin-bottom:0'>");
				foreach (object obj in this._menuItems)
				{
					MenuItem menuItem = (MenuItem)obj;
					menuItem.RenderAsNavigation(output, webPart);
				}
				output.Write("</ul>");
				SPMenu.RenderNavigationEndTag(output);
			}
		}

		// Token: 0x040187BE RID: 100286
		private MenuItemCollection _menuItems;

		// Token: 0x040187BF RID: 100287
		private bool _enabled = true;

		// Token: 0x040187C0 RID: 100288
		private bool _visible = true;

		// Token: 0x040187C1 RID: 100289
		private bool _checked;

		// Token: 0x040187C2 RID: 100290
		private string _caption = string.Empty;

		// Token: 0x040187C3 RID: 100291
		private bool _beginSection;

		// Token: 0x040187C4 RID: 100292
		private string _menuID = string.Empty;

		// Token: 0x040187C5 RID: 100293
		private string _popupText = string.Empty;

		// Token: 0x040187C6 RID: 100294
		private string _clientEvent = string.Empty;

		// Token: 0x040187C7 RID: 100295
		private WebPart _webPart;

		// Token: 0x040187C8 RID: 100296
		internal string ConfirmText = string.Empty;

		// Token: 0x040187C9 RID: 100297
		private string _icon = string.Empty;

		// Token: 0x040187CA RID: 100298
		internal bool NeedsEncoding = true;

		// Token: 0x040187CB RID: 100299
		private EventHandler _onClick;

		// Token: 0x040187CC RID: 100300
		private WebPartEventHandler _webPartVerbServerEvent;
	}
}
