using System;
using System.ComponentModel;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DA3 RID: 11683
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/PageViewer")]
	[SupportsAttributeMarkup(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class PageViewerWebPart : WebPart, IDesignTimeHtmlProvider
	{
		// Token: 0x1700937D RID: 37757
		// (get) Token: 0x0601C561 RID: 116065 RVA: 0x009A8C05 File Offset: 0x009A6E05
		internal string PageViewerStorageKey
		{
			get
			{
				return "MSOPageViewerWebPart_" + base.DomObjectID;
			}
		}

		// Token: 0x0601C562 RID: 116066 RVA: 0x009A8C18 File Offset: 0x009A6E18
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public PageViewerWebPart()
		{
			if (this.Title.Length == 0)
			{
				this.Title = WebPartPageResource.GetString("DefaultPageViewerWebPartTitle");
			}
			if (this.Description.Length == 0)
			{
				this.Description = WebPartPageResource.GetString("DefaultPageViewerWebPartDescription");
			}
		}

		// Token: 0x1700937E RID: 37758
		// (get) Token: 0x0601C563 RID: 116067 RVA: 0x009A8C6C File Offset: 0x009A6E6C
		internal new PageViewerWebPart WebPartDefault
		{
			get
			{
				return (PageViewerWebPart)base.WebPartDefault;
			}
		}

		// Token: 0x1700937F RID: 37759
		// (get) Token: 0x0601C565 RID: 116069 RVA: 0x009A8D04 File Offset: 0x009A6F04
		// (set) Token: 0x0601C564 RID: 116068 RVA: 0x009A8C7C File Offset: 0x009A6E7C
		[WebPartStorage(Storage.Shared)]
		[RequiresDesignerPermission]
		[Resources("ContentLinkLiteral", "Advanced", "ContentLink")]
		[XmlElement("ContentLink", IsNullable = false)]
		public string ContentLink
		{
			get
			{
				return Utility.GetMemberString(this._contentLink);
			}
			set
			{
				if (!string.IsNullOrEmpty(value) && base.ShouldValidate)
				{
					PathPattern pathPattern = Utility.CheckPath(value, PathPattern.All);
					if (pathPattern == PathPattern.None)
					{
						throw new ApplicationException();
					}
					if ((pathPattern & (PathPattern.File | PathPattern.Folder)) != PathPattern.None && PageViewerWebPart.IsInvalidIFramePath(value))
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidFilePath", new object[] { WebPartPageResource.GetString("LinkLiteral") }));
					}
					if (base.Web != null)
					{
						string text = Utility.ConvertServerLinksToRelative(value, base.Web);
						if (text != null)
						{
							value = text;
						}
					}
				}
				Utility.SetMemberString(ref this._contentLink, value);
			}
		}

		// Token: 0x0601C566 RID: 116070 RVA: 0x009A8D11 File Offset: 0x009A6F11
		public bool ShouldSerializeContentLink()
		{
			return base.SerializeAll || this.WebPartDefault._contentLink != this._contentLink;
		}

		// Token: 0x17009380 RID: 37760
		// (get) Token: 0x0601C568 RID: 116072 RVA: 0x009A8D3C File Offset: 0x009A6F3C
		// (set) Token: 0x0601C567 RID: 116071 RVA: 0x009A8D33 File Offset: 0x009A6F33
		[XmlElement("SourceType", IsNullable = false)]
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		public PathPattern SourceType
		{
			get
			{
				return this._sourceType;
			}
			set
			{
				this._sourceType = value;
			}
		}

		// Token: 0x0601C569 RID: 116073 RVA: 0x009A8D44 File Offset: 0x009A6F44
		public bool ShouldSerializeSourceType()
		{
			return base.SerializeAll || this.WebPartDefault._sourceType != this._sourceType;
		}

		// Token: 0x17009381 RID: 37761
		// (get) Token: 0x0601C56A RID: 116074 RVA: 0x009A8D66 File Offset: 0x009A6F66
		protected override bool OverflowAuto
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17009382 RID: 37762
		// (get) Token: 0x0601C56B RID: 116075 RVA: 0x009A8D69 File Offset: 0x009A6F69
		private bool ShouldRenderDefaultPreview
		{
			get
			{
				return base.RenderMode == RenderMode.Preview && this._contentLink == null;
			}
		}

		// Token: 0x0601C56C RID: 116076 RVA: 0x009A8D80 File Offset: 0x009A6F80
		private static bool IsInvalidIFramePath(string value)
		{
			if (value != null)
			{
				string fileName = Path.GetFileName(value);
				if (fileName.Length > 2)
				{
					int num = 0;
					while (num < fileName.Length && fileName[num] == '.')
					{
						num++;
					}
					return num == fileName.Length;
				}
			}
			return false;
		}

		// Token: 0x0601C56D RID: 116077 RVA: 0x009A8DC8 File Offset: 0x009A6FC8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void CreateWebPartMenu()
		{
			if (!base.DownLevelRender)
			{
				string text = ";MSOLayout_PageViewerMinimizeRestore(MenuWebPart,'" + this.PageViewerStorageKey + "');";
				MenuItem menuItem = base.WebPartMenu.MenuItems.ItemFromID("MSOMenu_Minimize");
				if (menuItem != null)
				{
					MenuItem menuItem2 = menuItem;
					menuItem2.ClientEvent += text;
				}
				MenuItem menuItem3 = base.WebPartMenu.MenuItems.ItemFromID("MSOMenu_Restore");
				if (menuItem3 != null)
				{
					MenuItem menuItem4 = menuItem3;
					menuItem4.ClientEvent += text;
				}
			}
		}

		// Token: 0x0601C56E RID: 116078 RVA: 0x009A8E4C File Offset: 0x009A704C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			if (this.ShouldRenderDefaultPreview)
			{
				writer.WriteLine(string.Concat(new string[]
				{
					"<img alt=\"",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PreviewImageLiteral")),
					"\" src=\"",
					SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(base.Web.Language) ? "images/cvpvwRTL.gif" : "images/cvpvw.gif")),
					"\"/>"
				}));
				return;
			}
			if (this._contentLink == null)
			{
				if (base.DesignMode)
				{
					writer.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PageViewerPartDefaultMessageDesignMode")));
				}
				if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
				{
					writer.WriteLine(SPHttpUtility.NoEncode(FrameworkClassesToolPart.CreateDefaultMessage(this, "PageViewerPartDefaultMessage")));
					return;
				}
			}
			else
			{
				if (!Utility.IsWebServiceRequest() && Utility.BrowserIsNetscape(this.Context.Request.Browser) && (this._sourceType & (PathPattern.File | PathPattern.Folder)) != PathPattern.None)
				{
					writer.WriteLine("<p class=\"UserGeneric\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentLinkNotSupportedMessage")) + "</p>");
					return;
				}
				string displayTitle = base.DisplayTitle;
				writer.AddAttribute("title", SPHttpUtility.HtmlEncode(displayTitle), false);
				writer.AddAttribute("frameBorder", "0", false);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.PageViewerStorageKey, false);
				writer.AddAttribute(HtmlTextWriterAttribute.Name, this.PageViewerStorageKey, false);
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%", false);
				if (base.Height.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Height, "100%", false);
				}
				if (this._inDesign)
				{
					writer.AddAttribute("src", SPHttpUtility.HtmlUrlAttributeEncode(this._contentLink), false);
				}
				else
				{
					string text = base.ReplaceTokens(this.ContentLink.Trim());
					if (this.ChromeState != PartChromeState.Minimized)
					{
						writer.AddAttribute("src", SPHttpUtility.HtmlUrlAttributeEncode(text), false);
					}
					writer.AddAttribute("ddf_src", SPHttpUtility.HtmlUrlAttributeEncode(text), false);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Iframe);
				writer.Write("<div class=\"UserGeneric\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("IFramesNotSupported")) + "</div>");
				writer.RenderEndTag();
			}
		}

		// Token: 0x0601C56F RID: 116079 RVA: 0x009A9062 File Offset: 0x009A7262
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return base.RenderWebPartForDesign();
		}

		// Token: 0x0601C570 RID: 116080 RVA: 0x009A906C File Offset: 0x009A726C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string LoadResource(string id)
		{
			string @string = WebPartPageResource.GetString(id);
			if (@string != null)
			{
				return @string;
			}
			return id;
		}

		// Token: 0x0601C571 RID: 116081 RVA: 0x009A9088 File Offset: 0x009A7288
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			webPartToolPart.Hide(WebPartToolPart.Properties.Direction);
			if (((base.WebPartManager != null && base.WebPartManager.CustomizationMode) || Utility.CheckForCustomToolpane(this.Page) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && (base.WebPartManager == null || (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))))
			{
				PageViewerToolpart pageViewerToolpart = new PageViewerToolpart();
				return new ToolPart[] { pageViewerToolpart, webPartToolPart };
			}
			MessageToolPart messageToolPart = new MessageToolPart(WebPartPageResource.GetString("PageViewerToolPartCaption"), WebPartPageResource.GetString("PageViewerToolPartNoRights"));
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			return new ToolPart[] { messageToolPart, webPartToolPart };
		}

		// Token: 0x04017927 RID: 96551
		private const string _pageViewerWebPartQualifier = "MSOPageViewerWebPart_";

		// Token: 0x04017928 RID: 96552
		private string _contentLink;

		// Token: 0x04017929 RID: 96553
		private PathPattern _sourceType = PathPattern.URL;
	}
}
