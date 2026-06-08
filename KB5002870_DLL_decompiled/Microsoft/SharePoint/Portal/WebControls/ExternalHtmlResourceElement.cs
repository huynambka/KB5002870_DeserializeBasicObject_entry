using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ExternalHtmlResourceElement : Control, IDesignTimeHtmlProvider
{
	public enum HtmlElementType
	{
		StylesheetLink,
		Script,
		Image
	}

	public ResourceFileContext FileContext
	{
		get
		{
			object obj = ViewState["FileContext"];
			if (obj == null)
			{
				return ResourceFileContext.Null;
			}
			return (ResourceFileContext)obj;
		}
		set
		{
			ViewState["FileContext"] = value;
		}
	}

	public string FileName
	{
		get
		{
			object obj = ViewState["FileName"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			ViewState["FileName"] = value;
		}
	}

	public HtmlElementType HtmlElement
	{
		get
		{
			object obj = ViewState["HtmlElement"];
			if (obj == null)
			{
				return HtmlElementType.StylesheetLink;
			}
			return (HtmlElementType)obj;
		}
		set
		{
			ViewState["HtmlElement"] = value;
		}
	}

	public string Width
	{
		get
		{
			object obj = ViewState["Width"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Width"] = value;
		}
	}

	public string Height
	{
		get
		{
			object obj = ViewState["Height"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Height"] = value;
		}
	}

	public string Alt
	{
		get
		{
			object obj = ViewState["Alt"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Alt"] = value;
		}
	}

	public string ResourceFileUrl
	{
		get
		{
			object obj = ViewState["ResourceFileUrl"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ResourceFileUrl"] = value;
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		EventArgs e = new EventArgs();
		OnInit(e);
		OnLoad(e);
		OnPreRender(e);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		Render(writer);
		return stringWriter.ToString();
	}

	protected override void Render(HtmlTextWriter output)
	{
		string urlAttributeToEncode = ((ResourceFileUrl != null && ResourceFileUrl.Length >= 1) ? ResourceFileUrl : ResourceFilePath.GetResourceFileUrl(FileContext, FileName));
		switch (HtmlElement)
		{
		case HtmlElementType.StylesheetLink:
			output.Write("<link rel=\"stylesheet\" type=\"text/css\" ");
			HttpEncodingUtility.HtmlUrlAttributeEncode("href", urlAttributeToEncode, output);
			output.Write(">");
			break;
		case HtmlElementType.Script:
			output.Write("<script ");
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", urlAttributeToEncode, output);
			output.Write("></script>");
			break;
		case HtmlElementType.Image:
			output.Write("<img ");
			HttpEncodingUtility.HtmlAttributeEncode("id", ClientID, output);
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", urlAttributeToEncode, output);
			if (Width != null && Width.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("width", Width, output);
			}
			if (Height != null && Height.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("height", Height, output);
			}
			if (Alt != null)
			{
				HttpEncodingUtility.HtmlAttributeEncode("alt", Alt, output);
			}
			output.Write("></img>");
			break;
		}
	}
}
