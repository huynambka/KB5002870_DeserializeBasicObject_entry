using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E34 RID: 11828
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/Image")]
	[SupportsAttributeMarkup(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ImageWebPart : WebPart, IDesignTimeHtmlProvider, ICellConsumer
	{
		// Token: 0x17009481 RID: 38017
		// (get) Token: 0x0601C97C RID: 117116 RVA: 0x009C29DE File Offset: 0x009C0BDE
		private string ImageStorageKey
		{
			get
			{
				return "MSOImageWebPart_" + base.DomObjectID;
			}
		}

		// Token: 0x0601C97D RID: 117117 RVA: 0x009C29F0 File Offset: 0x009C0BF0
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public ImageWebPart()
		{
			if (this.Title.Length == 0)
			{
				this.Title = WebPartPageResource.GetString("DefaultImageWebPartTitle");
			}
			if (this.Description.Length == 0)
			{
				this.Description = WebPartPageResource.GetString("DefaultImageWebPartDescription");
			}
		}

		// Token: 0x17009482 RID: 38018
		// (get) Token: 0x0601C97E RID: 117118 RVA: 0x009C2A56 File Offset: 0x009C0C56
		internal new ImageWebPart WebPartDefault
		{
			get
			{
				return (ImageWebPart)base.WebPartDefault;
			}
		}

		// Token: 0x17009483 RID: 38019
		// (get) Token: 0x0601C980 RID: 117120 RVA: 0x009C2AE7 File Offset: 0x009C0CE7
		// (set) Token: 0x0601C97F RID: 117119 RVA: 0x009C2A64 File Offset: 0x009C0C64
		[XmlElement("ImageLink", IsNullable = false)]
		[WebPartStorage(Storage.Shared)]
		[Resources("ImageLinkLiteral", "Advanced", "ImageLink")]
		public string ImageLink
		{
			get
			{
				return Utility.GetMemberString(this._imageLink);
			}
			set
			{
				if (!string.IsNullOrEmpty(value) && base.ShouldValidate && Utility.CheckPath(value, PathPattern.All) == PathPattern.None)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("ImageLinkLiteral") }));
				}
				if (base.ShouldValidate && !string.IsNullOrEmpty(value) && base.Web != null)
				{
					string text = Utility.ConvertServerLinksToRelative(value, base.Web);
					if (text != null)
					{
						value = text;
					}
				}
				Utility.SetMemberString(ref this._imageLink, value);
			}
		}

		// Token: 0x0601C981 RID: 117121 RVA: 0x009C2AF4 File Offset: 0x009C0CF4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601C982 RID: 117122 RVA: 0x009C2AF7 File Offset: 0x009C0CF7
		public bool ShouldSerializeImageLink()
		{
			return base.SerializeAll || this.WebPartDefault._imageLink != this._imageLink;
		}

		// Token: 0x17009484 RID: 38020
		// (get) Token: 0x0601C984 RID: 117124 RVA: 0x009C2B27 File Offset: 0x009C0D27
		// (set) Token: 0x0601C983 RID: 117123 RVA: 0x009C2B19 File Offset: 0x009C0D19
		[WebPartStorage(Storage.Shared)]
		[XmlElement("AlternativeText", IsNullable = false)]
		[Resources("AlternativeTextLiteral", "Advanced", "AlternativeText")]
		public string AlternativeText
		{
			get
			{
				return Utility.GetMemberString(this._alternativeText);
			}
			set
			{
				Utility.SetMemberString(ref this._alternativeText, value);
			}
		}

		// Token: 0x0601C985 RID: 117125 RVA: 0x009C2B34 File Offset: 0x009C0D34
		public bool ShouldSerializeAlternativeText()
		{
			return base.SerializeAll || this.WebPartDefault._alternativeText != this._alternativeText;
		}

		// Token: 0x17009485 RID: 38021
		// (get) Token: 0x0601C987 RID: 117127 RVA: 0x009C2B5F File Offset: 0x009C0D5F
		// (set) Token: 0x0601C986 RID: 117126 RVA: 0x009C2B56 File Offset: 0x009C0D56
		[XmlElement("VerticalAlignment")]
		[WebPartStorage(Storage.Shared)]
		[Resources("VerticalAlignmentLabel", "Advanced", "VerticalAlignment")]
		public VerticalAlignment VerticalAlignment
		{
			get
			{
				return this._verticalAlignment;
			}
			set
			{
				this._verticalAlignment = value;
			}
		}

		// Token: 0x0601C988 RID: 117128 RVA: 0x009C2B67 File Offset: 0x009C0D67
		public bool ShouldSerializeVerticalAlignment()
		{
			return base.SerializeAll || this.WebPartDefault._verticalAlignment != this._verticalAlignment;
		}

		// Token: 0x17009486 RID: 38022
		// (get) Token: 0x0601C98A RID: 117130 RVA: 0x009C2B92 File Offset: 0x009C0D92
		// (set) Token: 0x0601C989 RID: 117129 RVA: 0x009C2B89 File Offset: 0x009C0D89
		[Resources("HorizontalAlignmentLabel", "Advanced", "HorizontalAlignment")]
		[WebPartStorage(Storage.Shared)]
		[XmlElement("HorizontalAlignment")]
		public HorizontalAlignment HorizontalAlignment
		{
			get
			{
				return this._horizontalAlignment;
			}
			set
			{
				this._horizontalAlignment = value;
			}
		}

		// Token: 0x0601C98B RID: 117131 RVA: 0x009C2B9A File Offset: 0x009C0D9A
		public bool ShouldSerializeHorizontalAlignment()
		{
			return base.SerializeAll || this.WebPartDefault._horizontalAlignment != this._horizontalAlignment;
		}

		// Token: 0x17009487 RID: 38023
		// (get) Token: 0x0601C98D RID: 117133 RVA: 0x009C2C6C File Offset: 0x009C0E6C
		// (set) Token: 0x0601C98C RID: 117132 RVA: 0x009C2BBC File Offset: 0x009C0DBC
		[XmlElement("BackgroundColor")]
		[WebPartStorage(Storage.Shared)]
		[Resources("BackgroundColorLabel", "Advanced", "BackgroundColor")]
		public string BackgroundColor
		{
			get
			{
				return Utility.GetMemberString(this._backgroundColor);
			}
			set
			{
				if ((value != null && value.Length == 0) || string.Compare(value, "transparent", true, CultureInfo.InvariantCulture) == 0)
				{
					value = "transparent";
				}
				else if (base.ShouldValidate)
				{
					try
					{
						Color color = ColorTranslator.FromHtml(value);
						value = "#" + color.R.ToString("x2") + color.G.ToString("x2") + color.B.ToString("x2");
					}
					catch
					{
						throw new ApplicationException();
					}
				}
				Utility.SetMemberString(ref this._backgroundColor, value);
			}
		}

		// Token: 0x0601C98E RID: 117134 RVA: 0x009C2C79 File Offset: 0x009C0E79
		public bool ShouldSerializeBackgroundColor()
		{
			return base.SerializeAll || this.WebPartDefault._backgroundColor != this._backgroundColor;
		}

		// Token: 0x17009488 RID: 38024
		// (get) Token: 0x0601C98F RID: 117135 RVA: 0x009C2C9B File Offset: 0x009C0E9B
		private bool ShouldRenderDefaultPreview
		{
			get
			{
				return base.RenderMode == RenderMode.Preview && this._imageLink == null;
			}
		}

		// Token: 0x17009489 RID: 38025
		// (get) Token: 0x0601C990 RID: 117136 RVA: 0x009C2CB1 File Offset: 0x009C0EB1
		protected override bool OverflowAuto
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Page == null || !Utility.BrowserIsIE50(this.Context.Request.Browser);
			}
		}

		// Token: 0x1700948A RID: 38026
		// (get) Token: 0x0601C991 RID: 117137 RVA: 0x009C2CD5 File Offset: 0x009C0ED5
		internal bool IsConnected
		{
			get
			{
				return this._providerPartTitle != null;
			}
		}

		// Token: 0x140000AA RID: 170
		// (add) Token: 0x0601C992 RID: 117138 RVA: 0x009C2CE4 File Offset: 0x009C0EE4
		// (remove) Token: 0x0601C993 RID: 117139 RVA: 0x009C2D1C File Offset: 0x009C0F1C
		[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public event CellConsumerInitEventHandler CellConsumerInit;

		// Token: 0x0601C994 RID: 117140 RVA: 0x009C2D51 File Offset: 0x009C0F51
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return base.RenderWebPartForDesign();
		}

		// Token: 0x0601C995 RID: 117141 RVA: 0x009C2D5C File Offset: 0x009C0F5C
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

		// Token: 0x0601C996 RID: 117142 RVA: 0x009C2D78 File Offset: 0x009C0F78
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			webPartToolPart.Hide(WebPartToolPart.Properties.Direction);
			if ((base.WebPartManager != null && base.WebPartManager.CustomizationMode) || Utility.CheckForCustomToolpane(this.Page) || base.WebPartManager.ForWebPartRender || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe)
			{
				ImageToolpart imageToolpart = new ImageToolpart();
				return new ToolPart[] { imageToolpart, webPartToolPart };
			}
			MessageToolPart messageToolPart = new MessageToolPart(WebPartPageResource.GetString("ImageToolPartCaption"), WebPartPageResource.GetString("ImageToolPartNoRights"));
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			return new ToolPart[] { messageToolPart, webPartToolPart };
		}

		// Token: 0x0601C997 RID: 117143 RVA: 0x009C2E16 File Offset: 0x009C1016
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void CellProviderInit(object sender, CellProviderInitEventArgs cellProviderInitArgs)
		{
		}

		// Token: 0x0601C998 RID: 117144 RVA: 0x009C2E18 File Offset: 0x009C1018
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void CellReady(object sender, CellReadyEventArgs cellReadyArgs)
		{
			string text = string.Empty;
			this._cellReadyFired = true;
			if (cellReadyArgs != null && (cellReadyArgs.Cell == null || (text = cellReadyArgs.Cell.ToString()).Length == 0))
			{
				this._imageLink = null;
				return;
			}
			int num = text.IndexOf(", ");
			if (num >= 0)
			{
				text = text.Substring(0, num);
			}
			try
			{
				this.ImageLink = text;
			}
			catch
			{
				this._cellReadyError = true;
			}
		}

		// Token: 0x0601C999 RID: 117145 RVA: 0x009C2E98 File Offset: 0x009C1098
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void EnsureInterfaces()
		{
			base.RegisterInterface("MSOImageWebPart_CellConsumerInterface", "ICellConsumer", 1, ConnectionRunAt.Server, this, string.Empty, WebPartPageResource.GetString("ImagePartCellConsumerMenuText"), WebPartPageResource.GetString("ImagePartCellConsumerMenuDescriptionText"));
		}

		// Token: 0x0601C99A RID: 117146 RVA: 0x009C2ED4 File Offset: 0x009C10D4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override InitEventArgs GetInitEventArgs(string interfaceName)
		{
			if (interfaceName == "MSOImageWebPart_CellConsumerInterface")
			{
				return new CellConsumerInitEventArgs
				{
					FieldName = WebPartPageResource.GetString("ImagePartCellConsumerFieldName")
				};
			}
			return null;
		}

		// Token: 0x0601C99B RID: 117147 RVA: 0x009C2F07 File Offset: 0x009C1107
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601C99C RID: 117148 RVA: 0x009C2F0A File Offset: 0x009C110A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
			if (connectedPart == null)
			{
				return;
			}
			this._providerPartTitle = connectedPart.EffectiveTitle;
		}

		// Token: 0x0601C99D RID: 117149 RVA: 0x009C2F1C File Offset: 0x009C111C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationInit()
		{
			if (this.CellConsumerInit != null)
			{
				CellConsumerInitEventArgs e = new CellConsumerInitEventArgs();
				e.FieldName = "ImageLink";
				e.FieldDisplayName = WebPartPageResource.GetString("ImageLinkLiteral");
				this.CellConsumerInit(this, e);
			}
		}

		// Token: 0x0601C99E RID: 117150 RVA: 0x009C2F60 File Offset: 0x009C1160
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
					SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/ipvw.gif")),
					"\"/>"
				}));
				return;
			}
			if (this.IsConnected)
			{
				if (this._cellReadyError)
				{
					writer.WriteLine("<p class=\"UserGeneric\">" + SPHttpUtility.NoEncode(WebPartPageResource.GetString("ImagePartCellReadyErrorMessage", new object[] { this._providerPartTitle })) + "</p>");
					return;
				}
				if (!this._cellReadyFired || this._imageLink == null)
				{
					writer.WriteLine("<p class=\"UserGeneric\">" + SPHttpUtility.NoEncode(WebPartPageResource.GetString("ImagePartConnectedInitialMessage", new object[] { this._providerPartTitle })) + "</p>");
					return;
				}
			}
			else if (this._imageLink == null)
			{
				if (base.DesignMode)
				{
					writer.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImagePartDefaultMessageDesignMode")));
					return;
				}
				if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
				{
					writer.WriteLine(SPHttpUtility.NoEncode(FrameworkClassesToolPart.CreateDefaultMessage(this, "ImagePartDefaultMessage")));
				}
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", false);
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", false);
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
			writer.AddStyleAttribute("width", "100%");
			if (base.Height.Length > 0)
			{
				writer.AddStyleAttribute("height", SPHttpUtility.HtmlEncode(base.Height));
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddAttribute(HtmlTextWriterAttribute.Align, ImageWebPart.HorizontalAlignmentStrings[(int)this.HorizontalAlignment], false);
			writer.AddAttribute(HtmlTextWriterAttribute.Valign, ImageWebPart.VerticalAlignmentStrings[(int)this.VerticalAlignment], false);
			if (this.BackgroundColor.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Style, "background-color:" + this.BackgroundColor, false);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ImageStorageKey, false);
			if (this._inDesign)
			{
				writer.AddAttribute("src", SPHttpUtility.HtmlUrlAttributeEncode(this._imageLink), false);
			}
			else
			{
				string text = base.ReplaceTokens(this.ImageLink.Trim());
				if (Utility.BrowserIsNetscape(this.Context.Request.Browser))
				{
					if (text.Length > 1 && text[0] == '\\' && text[1] == '\\')
					{
						text = "file:///" + text;
					}
					else if (text.Length > 2 && text[1] == ':' && text[2] == '\\')
					{
						text = "file://" + text;
					}
				}
				writer.AddAttribute("src", SPHttpUtility.HtmlUrlAttributeEncode(text), false);
			}
			string text2 = string.Empty;
			if (this.AlternativeText.Trim().Length > 0)
			{
				text2 = this.AlternativeText;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(text2), false);
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x04017E62 RID: 97890
		private const string _imageWebPartQualifier = "MSOImageWebPart_";

		// Token: 0x04017E63 RID: 97891
		private const string _interfaceName = "MSOImageWebPart_CellConsumerInterface";

		// Token: 0x04017E64 RID: 97892
		private static string[] VerticalAlignmentStrings = new string[] { "top", "middle", "bottom" };

		// Token: 0x04017E65 RID: 97893
		private static string[] HorizontalAlignmentStrings = new string[] { "left", "center", "right" };

		// Token: 0x04017E66 RID: 97894
		private string _imageLink;

		// Token: 0x04017E67 RID: 97895
		private string _alternativeText;

		// Token: 0x04017E68 RID: 97896
		private VerticalAlignment _verticalAlignment = VerticalAlignment.Middle;

		// Token: 0x04017E69 RID: 97897
		private HorizontalAlignment _horizontalAlignment = HorizontalAlignment.Center;

		// Token: 0x04017E6A RID: 97898
		private string _backgroundColor = "transparent";

		// Token: 0x04017E6B RID: 97899
		private bool _cellReadyFired;

		// Token: 0x04017E6C RID: 97900
		private bool _cellReadyError;

		// Token: 0x04017E6D RID: 97901
		private string _providerPartTitle;
	}
}
