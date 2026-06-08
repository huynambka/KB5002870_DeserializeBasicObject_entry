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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/PageViewer")]
public sealed class PageViewerWebPart : WebPart, IDesignTimeHtmlProvider
{
	private const string _pageViewerWebPartQualifier = "MSOPageViewerWebPart_";

	private string _contentLink;

	private PathPattern _sourceType = PathPattern.URL;

	internal string PageViewerStorageKey => "MSOPageViewerWebPart_" + base.DomObjectID;

	internal new PageViewerWebPart WebPartDefault => (PageViewerWebPart)base.WebPartDefault;

	[RequiresDesignerPermission]
	[Resources("ContentLinkLiteral", "Advanced", "ContentLink")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("ContentLink", IsNullable = false)]
	public string ContentLink
	{
		get
		{
			return Utility.GetMemberString(_contentLink);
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
				if ((pathPattern & (PathPattern.File | PathPattern.Folder)) != PathPattern.None && IsInvalidIFramePath(value))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidFilePath", WebPartPageResource.GetString("LinkLiteral")));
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
			Utility.SetMemberString(ref _contentLink, value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("SourceType", IsNullable = false)]
	public PathPattern SourceType
	{
		get
		{
			return _sourceType;
		}
		set
		{
			_sourceType = value;
		}
	}

	protected override bool OverflowAuto
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	private bool ShouldRenderDefaultPreview
	{
		get
		{
			if (base.RenderMode == RenderMode.Preview)
			{
				return _contentLink == null;
			}
			return false;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public PageViewerWebPart()
	{
		if (Title.Length == 0)
		{
			Title = WebPartPageResource.GetString("DefaultPageViewerWebPartTitle");
		}
		if (Description.Length == 0)
		{
			Description = WebPartPageResource.GetString("DefaultPageViewerWebPartDescription");
		}
	}

	public bool ShouldSerializeContentLink()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._contentLink != _contentLink;
		}
		return true;
	}

	public bool ShouldSerializeSourceType()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._sourceType != _sourceType;
		}
		return true;
	}

	private static bool IsInvalidIFramePath(string value)
	{
		if (value != null)
		{
			string fileName = Path.GetFileName(value);
			if (fileName.Length > 2)
			{
				int i;
				for (i = 0; i < fileName.Length && fileName[i] == '.'; i++)
				{
				}
				return i == fileName.Length;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void CreateWebPartMenu()
	{
		if (!base.DownLevelRender)
		{
			string text = ";MSOLayout_PageViewerMinimizeRestore(MenuWebPart,'" + PageViewerStorageKey + "');";
			MenuItem menuItem = base.WebPartMenu.MenuItems.ItemFromID("MSOMenu_Minimize");
			if (menuItem != null)
			{
				menuItem.ClientEvent += text;
			}
			MenuItem menuItem2 = base.WebPartMenu.MenuItems.ItemFromID("MSOMenu_Restore");
			if (menuItem2 != null)
			{
				menuItem2.ClientEvent += text;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (ShouldRenderDefaultPreview)
		{
			writer.WriteLine("<img alt=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PreviewImageLiteral")) + "\" src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(base.Web.Language) ? "images/cvpvwRTL.gif" : "images/cvpvw.gif")) + "\"/>");
			return;
		}
		if (_contentLink == null)
		{
			if (base.DesignMode)
			{
				writer.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PageViewerPartDefaultMessageDesignMode")));
			}
			if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
			{
				writer.WriteLine(SPHttpUtility.NoEncode(FrameworkClassesToolPart.CreateDefaultMessage(this, "PageViewerPartDefaultMessage")));
			}
			return;
		}
		if (!Utility.IsWebServiceRequest() && Utility.BrowserIsNetscape(Context.Request.Browser) && (_sourceType & (PathPattern.File | PathPattern.Folder)) != PathPattern.None)
		{
			writer.WriteLine("<p class=\"UserGeneric\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentLinkNotSupportedMessage")) + "</p>");
			return;
		}
		string displayTitle = base.DisplayTitle;
		writer.AddAttribute("title", SPHttpUtility.HtmlEncode(displayTitle), fEndode: false);
		writer.AddAttribute("frameBorder", "0", fEndode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Id, PageViewerStorageKey, fEncode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Name, PageViewerStorageKey, fEncode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%", fEncode: false);
		if (base.Height.Length > 0)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Height, "100%", fEncode: false);
		}
		if (_inDesign)
		{
			writer.AddAttribute("src", SPHttpUtility.HtmlUrlAttributeEncode(_contentLink), fEndode: false);
		}
		else
		{
			string urlAttributeToEncode = ReplaceTokens(ContentLink.Trim());
			if (ChromeState != PartChromeState.Minimized)
			{
				writer.AddAttribute("src", SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode), fEndode: false);
			}
			writer.AddAttribute("ddf_src", SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode), fEndode: false);
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Iframe);
		writer.Write("<div class=\"UserGeneric\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("IFramesNotSupported")) + "</div>");
		writer.RenderEndTag();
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
		if (((base.WebPartManager != null && base.WebPartManager.CustomizationMode) || Utility.CheckForCustomToolpane(Page) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && (base.WebPartManager == null || (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))))
		{
			PageViewerToolpart pageViewerToolpart = new PageViewerToolpart();
			return new ToolPart[2] { pageViewerToolpart, webPartToolPart };
		}
		MessageToolPart messageToolPart = new MessageToolPart(WebPartPageResource.GetString("PageViewerToolPartCaption"), WebPartPageResource.GetString("PageViewerToolPartNoRights"));
		webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
		return new ToolPart[2] { messageToolPart, webPartToolPart };
	}
}
