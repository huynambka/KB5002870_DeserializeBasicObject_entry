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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/Image")]
public sealed class ImageWebPart : WebPart, IDesignTimeHtmlProvider, ICellConsumer
{
	private const string _imageWebPartQualifier = "MSOImageWebPart_";

	private const string _interfaceName = "MSOImageWebPart_CellConsumerInterface";

	private static string[] VerticalAlignmentStrings = new string[3] { "top", "middle", "bottom" };

	private static string[] HorizontalAlignmentStrings = new string[3] { "left", "center", "right" };

	private string _imageLink;

	private string _alternativeText;

	private VerticalAlignment _verticalAlignment = VerticalAlignment.Middle;

	private HorizontalAlignment _horizontalAlignment = HorizontalAlignment.Center;

	private string _backgroundColor = "transparent";

	private bool _cellReadyFired;

	private bool _cellReadyError;

	private string _providerPartTitle;

	private string ImageStorageKey => "MSOImageWebPart_" + base.DomObjectID;

	internal new ImageWebPart WebPartDefault => (ImageWebPart)base.WebPartDefault;

	[Resources("ImageLinkLiteral", "Advanced", "ImageLink")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("ImageLink", IsNullable = false)]
	public string ImageLink
	{
		get
		{
			return Utility.GetMemberString(_imageLink);
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && base.ShouldValidate && Utility.CheckPath(value, PathPattern.All) == PathPattern.None)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("ImageLinkLiteral")));
			}
			if (base.ShouldValidate && !string.IsNullOrEmpty(value) && base.Web != null)
			{
				string text = Utility.ConvertServerLinksToRelative(value, base.Web);
				if (text != null)
				{
					value = text;
				}
			}
			Utility.SetMemberString(ref _imageLink, value);
		}
	}

	[Resources("AlternativeTextLiteral", "Advanced", "AlternativeText")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("AlternativeText", IsNullable = false)]
	public string AlternativeText
	{
		get
		{
			return Utility.GetMemberString(_alternativeText);
		}
		set
		{
			Utility.SetMemberString(ref _alternativeText, value);
		}
	}

	[Resources("VerticalAlignmentLabel", "Advanced", "VerticalAlignment")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("VerticalAlignment")]
	public VerticalAlignment VerticalAlignment
	{
		get
		{
			return _verticalAlignment;
		}
		set
		{
			_verticalAlignment = value;
		}
	}

	[Resources("HorizontalAlignmentLabel", "Advanced", "HorizontalAlignment")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("HorizontalAlignment")]
	public HorizontalAlignment HorizontalAlignment
	{
		get
		{
			return _horizontalAlignment;
		}
		set
		{
			_horizontalAlignment = value;
		}
	}

	[Resources("BackgroundColorLabel", "Advanced", "BackgroundColor")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("BackgroundColor")]
	public string BackgroundColor
	{
		get
		{
			return Utility.GetMemberString(_backgroundColor);
		}
		set
		{
			if ((value != null && value.Length == 0) || string.Compare(value, "transparent", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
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
			Utility.SetMemberString(ref _backgroundColor, value);
		}
	}

	private bool ShouldRenderDefaultPreview
	{
		get
		{
			if (base.RenderMode == RenderMode.Preview)
			{
				return _imageLink == null;
			}
			return false;
		}
	}

	protected override bool OverflowAuto
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Page != null)
			{
				return !Utility.BrowserIsIE50(Context.Request.Browser);
			}
			return true;
		}
	}

	internal bool IsConnected => _providerPartTitle != null;

	[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public event CellConsumerInitEventHandler CellConsumerInit;

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public ImageWebPart()
	{
		if (Title.Length == 0)
		{
			Title = WebPartPageResource.GetString("DefaultImageWebPartTitle");
		}
		if (Description.Length == 0)
		{
			Description = WebPartPageResource.GetString("DefaultImageWebPartDescription");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	public bool ShouldSerializeImageLink()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._imageLink != _imageLink;
		}
		return true;
	}

	public bool ShouldSerializeAlternativeText()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._alternativeText != _alternativeText;
		}
		return true;
	}

	public bool ShouldSerializeVerticalAlignment()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._verticalAlignment != _verticalAlignment;
		}
		return true;
	}

	public bool ShouldSerializeHorizontalAlignment()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._horizontalAlignment != _horizontalAlignment;
		}
		return true;
	}

	public bool ShouldSerializeBackgroundColor()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._backgroundColor != _backgroundColor;
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return RenderWebPartForDesign();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string id)
	{
		string text = WebPartPageResource.GetString(id);
		if (text != null)
		{
			return text;
		}
		return id;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		WebPartToolPart webPartToolPart = new WebPartToolPart();
		webPartToolPart.Hide(WebPartToolPart.Properties.Direction);
		if ((base.WebPartManager != null && base.WebPartManager.CustomizationMode) || Utility.CheckForCustomToolpane(Page) || base.WebPartManager.ForWebPartRender || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe)
		{
			ImageToolpart imageToolpart = new ImageToolpart();
			return new ToolPart[2] { imageToolpart, webPartToolPart };
		}
		MessageToolPart messageToolPart = new MessageToolPart(WebPartPageResource.GetString("ImageToolPartCaption"), WebPartPageResource.GetString("ImageToolPartNoRights"));
		webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
		return new ToolPart[2] { messageToolPart, webPartToolPart };
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CellProviderInit(object sender, CellProviderInitEventArgs cellProviderInitArgs)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CellReady(object sender, CellReadyEventArgs cellReadyArgs)
	{
		string text = string.Empty;
		_cellReadyFired = true;
		if (cellReadyArgs != null && (cellReadyArgs.Cell == null || (text = cellReadyArgs.Cell.ToString()).Length == 0))
		{
			_imageLink = null;
			return;
		}
		int num = text.IndexOf(", ");
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		try
		{
			ImageLink = text;
		}
		catch
		{
			_cellReadyError = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void EnsureInterfaces()
	{
		RegisterInterface("MSOImageWebPart_CellConsumerInterface", "ICellConsumer", 1, ConnectionRunAt.Server, this, string.Empty, WebPartPageResource.GetString("ImagePartCellConsumerMenuText"), WebPartPageResource.GetString("ImagePartCellConsumerMenuDescriptionText"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override InitEventArgs GetInitEventArgs(string interfaceName)
	{
		if (interfaceName == "MSOImageWebPart_CellConsumerInterface")
		{
			CellConsumerInitEventArgs e = new CellConsumerInitEventArgs();
			e.FieldName = WebPartPageResource.GetString("ImagePartCellConsumerFieldName");
			return e;
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.Server;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
		if (connectedPart != null)
		{
			_providerPartTitle = connectedPart.EffectiveTitle;
		}
	}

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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (ShouldRenderDefaultPreview)
		{
			writer.WriteLine("<img alt=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PreviewImageLiteral")) + "\" src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/ipvw.gif")) + "\"/>");
			return;
		}
		if (IsConnected)
		{
			if (_cellReadyError)
			{
				writer.WriteLine("<p class=\"UserGeneric\">" + SPHttpUtility.NoEncode(WebPartPageResource.GetString("ImagePartCellReadyErrorMessage", _providerPartTitle)) + "</p>");
				return;
			}
			if (!_cellReadyFired || _imageLink == null)
			{
				writer.WriteLine("<p class=\"UserGeneric\">" + SPHttpUtility.NoEncode(WebPartPageResource.GetString("ImagePartConnectedInitialMessage", _providerPartTitle)) + "</p>");
				return;
			}
		}
		else if (_imageLink == null)
		{
			if (base.DesignMode)
			{
				writer.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ImagePartDefaultMessageDesignMode")));
			}
			else if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
			{
				writer.WriteLine(SPHttpUtility.NoEncode(FrameworkClassesToolPart.CreateDefaultMessage(this, "ImagePartDefaultMessage")));
			}
			return;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", fEncode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", fEncode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
		writer.AddStyleAttribute("width", "100%");
		if (base.Height.Length > 0)
		{
			writer.AddStyleAttribute("height", SPHttpUtility.HtmlEncode(base.Height));
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.AddAttribute(HtmlTextWriterAttribute.Align, HorizontalAlignmentStrings[(int)HorizontalAlignment], fEncode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Valign, VerticalAlignmentStrings[(int)VerticalAlignment], fEncode: false);
		if (BackgroundColor.Length > 0)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "background-color:" + BackgroundColor, fEncode: false);
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ImageStorageKey, fEncode: false);
		if (_inDesign)
		{
			writer.AddAttribute("src", SPHttpUtility.HtmlUrlAttributeEncode(_imageLink), fEndode: false);
		}
		else
		{
			string text = ReplaceTokens(ImageLink.Trim());
			if (Utility.BrowserIsNetscape(Context.Request.Browser))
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
			writer.AddAttribute("src", SPHttpUtility.HtmlUrlAttributeEncode(text), fEndode: false);
		}
		string valueToEncode = string.Empty;
		if (AlternativeText.Trim().Length > 0)
		{
			valueToEncode = AlternativeText;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.Img);
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}
}
