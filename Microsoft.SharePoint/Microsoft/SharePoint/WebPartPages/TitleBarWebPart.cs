using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F5D RID: 12125
	[SupportsAttributeMarkup(true)]
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/TitleBar")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TitleBarWebPart : WebPart, IDesignTimeHtmlProvider
	{
		// Token: 0x1700978B RID: 38795
		// (get) Token: 0x0601D665 RID: 120421 RVA: 0x00A1C5BE File Offset: 0x00A1A7BE
		private bool CaptionExists
		{
			get
			{
				return this.HeaderCaption != null && this.HeaderCaption.Length != 0;
			}
		}

		// Token: 0x1700978C RID: 38796
		// (get) Token: 0x0601D666 RID: 120422 RVA: 0x00A1C5DB File Offset: 0x00A1A7DB
		// (set) Token: 0x0601D667 RID: 120423 RVA: 0x00A1C5E4 File Offset: 0x00A1A7E4
		[DefaultValue("")]
		[WebPartStorage(Storage.Shared)]
		public string HeaderCaption
		{
			get
			{
				return this._headerCaption;
			}
			set
			{
				string text = value;
				if (text.Length > 100)
				{
					text = text.Substring(0, 100);
				}
				this._headerCaption = text;
			}
		}

		// Token: 0x1700978D RID: 38797
		// (get) Token: 0x0601D669 RID: 120425 RVA: 0x00A1C640 File Offset: 0x00A1A840
		// (set) Token: 0x0601D668 RID: 120424 RVA: 0x00A1C610 File Offset: 0x00A1A810
		[DefaultValue("")]
		[WebPartStorage(Storage.Shared)]
		public string HeaderDescription
		{
			get
			{
				return this._headerDescription;
			}
			set
			{
				string text = value;
				if (text.Length > 255)
				{
					text = text.Substring(0, 255);
				}
				this._headerDescription = text;
			}
		}

		// Token: 0x1700978E RID: 38798
		// (get) Token: 0x0601D66B RID: 120427 RVA: 0x00A1C69B File Offset: 0x00A1A89B
		// (set) Token: 0x0601D66A RID: 120426 RVA: 0x00A1C648 File Offset: 0x00A1A848
		[WebPartStorage(Storage.Shared)]
		[DefaultValue("")]
		public string Image
		{
			get
			{
				return this._image;
			}
			set
			{
				if (!string.IsNullOrEmpty(value) && base.ShouldValidate && Utility.CheckPath(value, PathPattern.All) == PathPattern.None)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("TitlePartImage") }));
				}
				this._image = value;
			}
		}

		// Token: 0x1700978F RID: 38799
		// (get) Token: 0x0601D66D RID: 120429 RVA: 0x00A1C6AC File Offset: 0x00A1A8AC
		// (set) Token: 0x0601D66C RID: 120428 RVA: 0x00A1C6A3 File Offset: 0x00A1A8A3
		[DefaultValue("")]
		[WebPartStorage(Storage.Shared)]
		public string HeaderTitle
		{
			get
			{
				return this._headerTitle;
			}
			set
			{
				this._headerTitle = value;
			}
		}

		// Token: 0x0601D66E RID: 120430 RVA: 0x00A1C6B4 File Offset: 0x00A1A8B4
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public TitleBarWebPart()
		{
			this.ChromeType = PartChromeType.None;
			base.UseDefaultStyles = false;
			this.AllowClose = false;
			this.AllowMinimize = false;
			this.Title = WebPartPageResource.GetString("WebPartPageTitleBar");
		}

		// Token: 0x0601D66F RID: 120431 RVA: 0x00A1C73C File Offset: 0x00A1A93C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			if (base.WebPartManager != null && base.WebPartManager.PersonalizationMode)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("TitlePartPersonalizationError"));
			}
			return new ToolPart[]
			{
				new TitleBarToolPart(this)
			};
		}

		// Token: 0x0601D670 RID: 120432 RVA: 0x00A1C781 File Offset: 0x00A1A981
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void CreateWebPartMenu()
		{
			base.WebPartMenu = null;
		}

		// Token: 0x0601D671 RID: 120433 RVA: 0x00A1C78C File Offset: 0x00A1A98C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.WebPartManager != null)
			{
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					this._defaultImage = new SiteLogoImage();
					this._defaultImage.ID = this.ID + "_sli";
					this._defaultImage.LogoImageUrl = SPUtility.ContextLayoutsFolder + "/images/siteicon.png";
					this.Controls.Add(this._defaultImage);
				}
				this._authenticationButton = new AuthenticationButton();
				this.Controls.Add(this._authenticationButton);
				if (base.WebPartManager != null && base.WebPartManager.ValidZonesForSettings && base.RenderMode != RenderMode.Preview)
				{
					this._settingsLink = new SettingsLink();
					this.Controls.Add(this._settingsLink);
				}
			}
		}

		// Token: 0x0601D672 RID: 120434 RVA: 0x00A1C854 File Offset: 0x00A1AA54
		private void RenderTitleCell(HtmlTextWriter output)
		{
			string text = Utility.MakeLayoutsRootServerRelative("images/blank.gif");
			output.AddStyleAttribute("padding-left", "5px");
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode((base.RenderMode == RenderMode.Preview) ? WebPartPageResource.GetString("TitlePartToolTip") : this.HeaderDescription), false);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-titlewpTitleArea", false);
			output.AddAttribute(HtmlTextWriterAttribute.Name, SPHttpUtility.HtmlEncode("titlewpTitleArea"));
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			SPWeb spweb = null;
			if (base.WebPartManager != null)
			{
				spweb = base.WebPartManager.Web;
			}
			if (spweb == null || spweb.UIVersion < 4)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Height, "3px", false);
				output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(text), false);
				output.AddAttribute(HtmlTextWriterAttribute.Alt, "", false);
				output.RenderBeginTag(HtmlTextWriterTag.Img);
				output.RenderEndTag();
				output.Write("<br />");
			}
			this.RegisterClientCodeMoveSiteTitleNode();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-pagetitle", false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			if (base.RenderMode == RenderMode.Preview)
			{
				output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TitlePartTitle")));
			}
			else
			{
				output.Write(SPHttpUtility.HtmlEncode(this.HeaderTitle));
			}
			output.RenderEndTag();
			if (this.CaptionExists || base.RenderMode == RenderMode.Preview)
			{
				output.Write("<br />");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-pagecaption", false);
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				output.RenderBeginTag(HtmlTextWriterTag.Nobr);
				if (base.RenderMode == RenderMode.Preview)
				{
					output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TitlePartCaption")));
				}
				else
				{
					output.Write(SPHttpUtility.HtmlEncode(this.HeaderCaption));
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderEndTag();
		}

		// Token: 0x0601D673 RID: 120435 RVA: 0x00A1CA04 File Offset: 0x00A1AC04
		private void RegisterClientCodeMoveSiteTitleNode()
		{
			if (this.Page != null)
			{
				if (!SPKillSwitch.IsActivated(Utility.registerBrowserScriptKillswitch, "3/10/2017", "SPPPLAT_3101941"))
				{
					string text = Utility.RegisterBrowserScriptFile(this, this.Page);
					if (text != null)
					{
						SPPageContentManager.RegisterStartupScript(this.Page, typeof(TitleBarWebPart), "MoveSiteTitle", "_spBodyOnLoadFunctions.push(function() {\r\n                              EnsureScriptFunc('" + text + "', 'MoveSiteTitle', function () {\r\n                                MoveSiteTitle();\r\n                              });\r\n                            });");
						return;
					}
				}
				else
				{
					SPPageContentManager.RegisterStartupScript(this.Page, typeof(TitleBarWebPart), "MoveSiteTitle", "MoveSiteTitle();");
				}
			}
		}

		// Token: 0x0601D674 RID: 120436 RVA: 0x00A1CA89 File Offset: 0x00A1AC89
		private string GetImageToRender()
		{
			if (string.IsNullOrEmpty(this._image))
			{
				return this._defaultImage.LogoImageUrl;
			}
			return this._image;
		}

		// Token: 0x0601D675 RID: 120437 RVA: 0x00A1CAAC File Offset: 0x00A1ACAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			if (this.Page != null && !base.DesignMode && string.IsNullOrEmpty(this.Page.MasterPageFile))
			{
				this._renderVersion = TitleBarWebPartRenderVersion.WssV2;
			}
			if (this._renderVersion == TitleBarWebPartRenderVersion.WssV2)
			{
				output.Write("<div class=\"ms-titleareaframe\">");
			}
			else
			{
				output.Write("<div>");
			}
			if (this.Page != null)
			{
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(TitleBarWebPart), "TitleWebPartVariables", "var TitleWPID = '" + this.ID + "';");
			}
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			output.AddAttribute(HtmlTextWriterAttribute.Id, this._headerID, false);
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", false);
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddStyleAttribute("width", "100%");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", false);
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			if (!string.IsNullOrEmpty(this.GetImageToRender()) || base.RenderMode == RenderMode.Preview)
			{
				string text = ((base.RenderMode == RenderMode.Preview) ? this._defaultImage.LogoImageUrl : this.GetImageToRender());
				if (this.Page != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("var logoImg = documentGetElementsByName('onetidHeadbnnr0');");
					stringBuilder.AppendLine("if (logoImg != undefined && logoImg[0] != undefined)");
					stringBuilder.AppendLine("logoImg[0].src='" + SPHttpUtility.HtmlUrlAttributeEncode(text) + "';");
					SPPageContentManager.RegisterStartupScript(this.Page, typeof(TitleBarWebPart), "ChangeImageUrl", stringBuilder.ToString());
				}
				else
				{
					output.AddStyleAttribute("padding-left", "5");
					output.AddAttribute("valign", "middle", false);
					output.AddAttribute(HtmlTextWriterAttribute.Align, "left", false);
					output.RenderBeginTag(HtmlTextWriterTag.Td);
					output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.HtmlUrlAttributeEncode(text), false);
					output.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", false);
					output.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TitlePartImageAltText")), false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Icon")), false);
					output.RenderBeginTag(HtmlTextWriterTag.Img);
					output.RenderEndTag();
					output.RenderEndTag();
				}
			}
			this.RenderTitleCell(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			if (this._renderVersion == TitleBarWebPartRenderVersion.WssV2)
			{
				if (this._authenticationButton != null)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Align, "right", false);
					output.RenderBeginTag(HtmlTextWriterTag.Td);
					this._authenticationButton.RenderControl(output);
					output.RenderEndTag();
				}
				if (this._settingsLink != null || base.RenderMode == RenderMode.Preview)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Align, "right", false);
					output.AddAttribute(HtmlTextWriterAttribute.Valign, "bottom", false);
					output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPLink", false);
					output.AddAttribute(HtmlTextWriterAttribute.Style, "padding:5px", false);
					output.RenderBeginTag(HtmlTextWriterTag.Td);
					output.RenderBeginTag(HtmlTextWriterTag.Nobr);
					output.AddAttribute(HtmlTextWriterAttribute.Style, base.DownLevelRender ? "width:100%;padding:2" : "width:100%", false);
					output.AddAttribute("onmouseover", "this.className = 'ms-HoverCellActive';", false);
					output.AddAttribute("onmouseout", "this.className = 'ms-HoverCellInActive';", false);
					output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-HoverCellInActive", false);
					output.RenderBeginTag(HtmlTextWriterTag.Span);
					if (base.RenderMode == RenderMode.Preview)
					{
						output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ModifySharedPage")));
					}
					else
					{
						if (!base.DownLevelRender)
						{
							this._settingsLink.AddToAttributeString("style", "width:100%;padding:2 0 2 5;");
						}
						this._settingsLink.RenderControl(output);
					}
					output.RenderEndTag();
					output.RenderEndTag();
					output.RenderEndTag();
				}
			}
			else if (base.BrowserDesignMode && (current == null || (current != null && (!current.Enabled || !current.CommandUIVisible || !current.Visible))))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Align, "right", false);
				output.AddAttribute(HtmlTextWriterAttribute.Valign, "bottom", false);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPLink", false);
				output.AddAttribute(HtmlTextWriterAttribute.Style, "padding:1px", false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderEditPartLink(output);
				output.RenderEndTag();
			}
			else
			{
				this.RenderEditPartLink(output, false);
			}
			output.RenderEndTag();
			output.RenderEndTag();
			output.Write("</div>");
		}

		// Token: 0x0601D676 RID: 120438 RVA: 0x00A1CF10 File Offset: 0x00A1B110
		private void RenderEditPartLink(HtmlTextWriter output, bool visible)
		{
			string text = string.Concat(new string[]
			{
				"javascript:MSOTlPn_ShowToolPane2Wrapper('",
				global::System.Web.UI.WebControls.WebParts.WebPartManager.EditDisplayMode.Name,
				"', ",
				PostbackSource.ChromeProperties.ToString("D"),
				", '",
				this.ID,
				"')"
			});
			output.RenderBeginTag(HtmlTextWriterTag.Nobr);
			output.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.NoEncode(text), false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, SPHttpUtility.NoEncode("EditTitleBar"), false);
			if (!visible)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Style, SPHttpUtility.NoEncode("display:none;"), false);
			}
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TitlePartEditPageProperties")));
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0601D677 RID: 120439 RVA: 0x00A1CFDD File Offset: 0x00A1B1DD
		private void RenderEditPartLink(HtmlTextWriter output)
		{
			this.RenderEditPartLink(output, true);
		}

		// Token: 0x0601D678 RID: 120440 RVA: 0x00A1CFE7 File Offset: 0x00A1B1E7
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return base.RenderWebPartForDesign();
		}

		// Token: 0x04018A2F RID: 100911
		private SettingsLink _settingsLink;

		// Token: 0x04018A30 RID: 100912
		private AuthenticationButton _authenticationButton;

		// Token: 0x04018A31 RID: 100913
		private string _image = string.Empty;

		// Token: 0x04018A32 RID: 100914
		private SiteLogoImage _defaultImage = new SiteLogoImage();

		// Token: 0x04018A33 RID: 100915
		private TitleBarWebPartRenderVersion _renderVersion = TitleBarWebPartRenderVersion.WssV3;

		// Token: 0x04018A34 RID: 100916
		private string _headerTitle = string.Empty;

		// Token: 0x04018A35 RID: 100917
		private string _headerCaption = string.Empty;

		// Token: 0x04018A36 RID: 100918
		private string _headerDescription = string.Empty;

		// Token: 0x04018A37 RID: 100919
		private string _headerID = "MSOWebPart_Header";
	}
}
