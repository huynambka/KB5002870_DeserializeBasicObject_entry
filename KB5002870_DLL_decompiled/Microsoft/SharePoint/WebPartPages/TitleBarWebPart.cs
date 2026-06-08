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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/TitleBar")]
public sealed class TitleBarWebPart : WebPart, IDesignTimeHtmlProvider
{
	private SettingsLink _settingsLink;

	private AuthenticationButton _authenticationButton;

	private string _image = string.Empty;

	private SiteLogoImage _defaultImage = new SiteLogoImage();

	private TitleBarWebPartRenderVersion _renderVersion = TitleBarWebPartRenderVersion.WssV3;

	private string _headerTitle = string.Empty;

	private string _headerCaption = string.Empty;

	private string _headerDescription = string.Empty;

	private string _headerID = "MSOWebPart_Header";

	private bool CaptionExists
	{
		get
		{
			if (HeaderCaption != null)
			{
				return HeaderCaption.Length != 0;
			}
			return false;
		}
	}

	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string HeaderCaption
	{
		get
		{
			return _headerCaption;
		}
		set
		{
			string text = value;
			if (text.Length > 100)
			{
				text = text.Substring(0, 100);
			}
			_headerCaption = text;
		}
	}

	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string HeaderDescription
	{
		get
		{
			return _headerDescription;
		}
		set
		{
			string text = value;
			if (text.Length > 255)
			{
				text = text.Substring(0, 255);
			}
			_headerDescription = text;
		}
	}

	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string Image
	{
		get
		{
			return _image;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && base.ShouldValidate && Utility.CheckPath(value, PathPattern.All) == PathPattern.None)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("TitlePartImage")));
			}
			_image = value;
		}
	}

	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string HeaderTitle
	{
		get
		{
			return _headerTitle;
		}
		set
		{
			_headerTitle = value;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public TitleBarWebPart()
	{
		ChromeType = PartChromeType.None;
		base.UseDefaultStyles = false;
		AllowClose = false;
		AllowMinimize = false;
		Title = WebPartPageResource.GetString("WebPartPageTitleBar");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		if (base.WebPartManager != null && base.WebPartManager.PersonalizationMode)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("TitlePartPersonalizationError"));
		}
		return new ToolPart[1]
		{
			new TitleBarToolPart(this)
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void CreateWebPartMenu()
	{
		base.WebPartMenu = null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.WebPartManager != null)
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				_defaultImage = new SiteLogoImage();
				_defaultImage.ID = ID + "_sli";
				_defaultImage.LogoImageUrl = SPUtility.ContextLayoutsFolder + "/images/siteicon.png";
				Controls.Add(_defaultImage);
			}
			_authenticationButton = new AuthenticationButton();
			Controls.Add(_authenticationButton);
			if (base.WebPartManager != null && base.WebPartManager.ValidZonesForSettings && base.RenderMode != RenderMode.Preview)
			{
				_settingsLink = new SettingsLink();
				Controls.Add(_settingsLink);
			}
		}
	}

	private void RenderTitleCell(HtmlTextWriter output)
	{
		string valueToEncode = Utility.MakeLayoutsRootServerRelative("images/blank.gif");
		output.AddStyleAttribute("padding-left", "5px");
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode((base.RenderMode == RenderMode.Preview) ? WebPartPageResource.GetString("TitlePartToolTip") : HeaderDescription), fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-titlewpTitleArea", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Name, SPHttpUtility.HtmlEncode("titlewpTitleArea"));
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		SPWeb sPWeb = null;
		if (base.WebPartManager != null)
		{
			sPWeb = base.WebPartManager.Web;
		}
		if (sPWeb == null || sPWeb.UIVersion < 4)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Height, "3px", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(valueToEncode), fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Alt, "", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.Write("<br />");
		}
		RegisterClientCodeMoveSiteTitleNode();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-pagetitle", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Span);
		if (base.RenderMode == RenderMode.Preview)
		{
			output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TitlePartTitle")));
		}
		else
		{
			output.Write(SPHttpUtility.HtmlEncode(HeaderTitle));
		}
		output.RenderEndTag();
		if (CaptionExists || base.RenderMode == RenderMode.Preview)
		{
			output.Write("<br />");
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-pagecaption", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.RenderBeginTag(HtmlTextWriterTag.Nobr);
			if (base.RenderMode == RenderMode.Preview)
			{
				output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TitlePartCaption")));
			}
			else
			{
				output.Write(SPHttpUtility.HtmlEncode(HeaderCaption));
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.RenderEndTag();
	}

	private void RegisterClientCodeMoveSiteTitleNode()
	{
		if (Page == null)
		{
			return;
		}
		if (!SPKillSwitch.IsActivated(Utility.registerBrowserScriptKillswitch, "3/10/2017", "SPPPLAT_3101941"))
		{
			string text = Utility.RegisterBrowserScriptFile(this, Page);
			if (text != null)
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(TitleBarWebPart), "MoveSiteTitle", "_spBodyOnLoadFunctions.push(function() {\r\n                              EnsureScriptFunc('" + text + "', 'MoveSiteTitle', function () {\r\n                                MoveSiteTitle();\r\n                              });\r\n                            });");
			}
		}
		else
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(TitleBarWebPart), "MoveSiteTitle", "MoveSiteTitle();");
		}
	}

	private string GetImageToRender()
	{
		if (string.IsNullOrEmpty(_image))
		{
			return _defaultImage.LogoImageUrl;
		}
		return _image;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (Page != null && !base.DesignMode && string.IsNullOrEmpty(Page.MasterPageFile))
		{
			_renderVersion = TitleBarWebPartRenderVersion.WssV2;
		}
		if (_renderVersion == TitleBarWebPartRenderVersion.WssV2)
		{
			output.Write("<div class=\"ms-titleareaframe\">");
		}
		else
		{
			output.Write("<div>");
		}
		if (Page != null)
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(TitleBarWebPart), "TitleWebPartVariables", "var TitleWPID = '" + ID + "';");
		}
		SPRibbon current = SPRibbon.GetCurrent(Page);
		output.AddAttribute(HtmlTextWriterAttribute.Id, _headerID, fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddStyleAttribute("width", "100%");
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		if (!string.IsNullOrEmpty(GetImageToRender()) || base.RenderMode == RenderMode.Preview)
		{
			string urlAttributeToEncode = ((base.RenderMode == RenderMode.Preview) ? _defaultImage.LogoImageUrl : GetImageToRender());
			if (Page != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("var logoImg = documentGetElementsByName('onetidHeadbnnr0');");
				stringBuilder.AppendLine("if (logoImg != undefined && logoImg[0] != undefined)");
				stringBuilder.AppendLine("logoImg[0].src='" + SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode) + "';");
				SPPageContentManager.RegisterStartupScript(Page, typeof(TitleBarWebPart), "ChangeImageUrl", stringBuilder.ToString());
			}
			else
			{
				output.AddStyleAttribute("padding-left", "5");
				output.AddAttribute("valign", "middle", fEndode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Align, "left", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode), fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TitlePartImageAltText")), fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Icon")), fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Img);
				output.RenderEndTag();
				output.RenderEndTag();
			}
		}
		RenderTitleCell(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		if (_renderVersion == TitleBarWebPartRenderVersion.WssV2)
		{
			if (_authenticationButton != null)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Align, "right", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				_authenticationButton.RenderControl(output);
				output.RenderEndTag();
			}
			if (_settingsLink != null || base.RenderMode == RenderMode.Preview)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Align, "right", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Valign, "bottom", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPLink", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Style, "padding:5px", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.RenderBeginTag(HtmlTextWriterTag.Nobr);
				output.AddAttribute(HtmlTextWriterAttribute.Style, base.DownLevelRender ? "width:100%;padding:2" : "width:100%", fEncode: false);
				output.AddAttribute("onmouseover", "this.className = 'ms-HoverCellActive';", fEndode: false);
				output.AddAttribute("onmouseout", "this.className = 'ms-HoverCellInActive';", fEndode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-HoverCellInActive", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				if (base.RenderMode == RenderMode.Preview)
				{
					output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ModifySharedPage")));
				}
				else
				{
					if (!base.DownLevelRender)
					{
						_settingsLink.AddToAttributeString("style", "width:100%;padding:2 0 2 5;");
					}
					_settingsLink.RenderControl(output);
				}
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
		}
		else if (base.BrowserDesignMode && (current == null || (current != null && (!current.Enabled || !current.CommandUIVisible || !current.Visible))))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Align, "right", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Valign, "bottom", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPLink", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Style, "padding:1px", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			RenderEditPartLink(output);
			output.RenderEndTag();
		}
		else
		{
			RenderEditPartLink(output, visible: false);
		}
		output.RenderEndTag();
		output.RenderEndTag();
		output.Write("</div>");
	}

	private void RenderEditPartLink(HtmlTextWriter output, bool visible)
	{
		string valueToEncode = "javascript:MSOTlPn_ShowToolPane2Wrapper('" + System.Web.UI.WebControls.WebParts.WebPartManager.EditDisplayMode.Name + "', " + PostbackSource.ChromeProperties.ToString("D") + ", '" + ID + "')";
		output.RenderBeginTag(HtmlTextWriterTag.Nobr);
		output.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.NoEncode(valueToEncode), fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Id, SPHttpUtility.NoEncode("EditTitleBar"), fEncode: false);
		if (!visible)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Style, SPHttpUtility.NoEncode("display:none;"), fEncode: false);
		}
		output.RenderBeginTag(HtmlTextWriterTag.A);
		output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TitlePartEditPageProperties")));
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private void RenderEditPartLink(HtmlTextWriter output)
	{
		RenderEditPartLink(output, visible: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return RenderWebPartForDesign();
	}
}
