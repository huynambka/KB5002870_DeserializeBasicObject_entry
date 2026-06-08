using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class FormItemRow : Control
{
	private bool m_fIndentation;

	private string m_strTextClass = "ms-descriptiontext ms-vb";

	protected string ImageUrl;

	protected string ImageUrl2;

	private int m_iImg2Width = 8;

	protected string NavigateUrl;

	public bool Indentation
	{
		get
		{
			return m_fIndentation;
		}
		set
		{
			m_fIndentation = value;
		}
	}

	public string TextClass
	{
		get
		{
			return m_strTextClass;
		}
		set
		{
			m_strTextClass = value;
		}
	}

	public string ImageUrlFileName
	{
		get
		{
			object obj = ViewState["ImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ImageUrlFileName"] = value;
			ImageUrlFileContext = ImageUrlFileContext;
		}
	}

	public ResourceFileContext ImageUrlFileContext
	{
		get
		{
			object obj = ViewState["ImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["ImageUrlFileContext"] = value;
			if (ImageUrlFileName != null && ImageUrlFileName.Length > 0)
			{
				ImageUrl = ResourceFilePath.GetResourceFileUrl(value, ImageUrlFileName);
			}
			else
			{
				ImageUrl = string.Empty;
			}
		}
	}

	public string ImageUrl2FileName
	{
		get
		{
			object obj = ViewState["ImageUrl2FileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ImageUrl2FileName"] = value;
			ImageUrl2FileContext = ImageUrl2FileContext;
		}
	}

	public ResourceFileContext ImageUrl2FileContext
	{
		get
		{
			object obj = ViewState["ImageUrl2FileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["ImageUrl2FileContext"] = value;
			if (ImageUrl2FileName != null && ImageUrl2FileName.Length > 0)
			{
				ImageUrl2 = ResourceFilePath.GetResourceFileUrl(value, ImageUrl2FileName);
			}
			else
			{
				ImageUrl2 = string.Empty;
			}
		}
	}

	public int Img2Width
	{
		get
		{
			return m_iImg2Width;
		}
		set
		{
			m_iImg2Width = value;
		}
	}

	public string Text
	{
		get
		{
			object obj = ViewState["Text"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Text"] = value;
		}
	}

	public LocStringId TextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TextLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["TextLocId"] = value;
			Text = StringResourceManager.GetString(value);
		}
	}

	public int TextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TextLocId;
		}
		set
		{
			TextLocId = (LocStringId)value;
		}
	}

	public string NavigateUrlFileName
	{
		get
		{
			object obj = ViewState["NavigateUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["NavigateUrlFileName"] = value;
			NavigateUrlFileContext = NavigateUrlFileContext;
		}
	}

	public ResourceFileContext NavigateUrlFileContext
	{
		get
		{
			object obj = ViewState["NavigateUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["NavigateUrlFileContext"] = value;
			if (NavigateUrlFileName != null && NavigateUrlFileName.Length > 0)
			{
				NavigateUrl = ResourceFilePath.GetResourceFileUrl(value, NavigateUrlFileName);
			}
			else
			{
				NavigateUrl = string.Empty;
			}
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		string text = "";
		if (!string.IsNullOrEmpty(TextClass))
		{
			text = " class=\"" + HttpEncodingUtility.HtmlAttributeEncode(TextClass) + "\"";
		}
		output.Write("<tr>");
		if (Indentation)
		{
			output.Write("<td valign=\"top\">");
		}
		else
		{
			output.Write("<td valign=\"top\" ColSpan=\"2\"" + text + ">");
		}
		if (!string.IsNullOrEmpty(ImageUrl))
		{
			output.Write("<img alt=\"\" ");
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", ImageUrl, output);
			output.Write("/>");
		}
		if (!string.IsNullOrEmpty(ImageUrl2))
		{
			output.Write("<img alt=\"\" width='");
			output.Write(HttpEncodingUtility.HtmlAttributeEncode(Convert.ToString(Img2Width, CultureInfo.CurrentCulture)) + "' ");
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", ImageUrl2, output);
			output.Write("/>");
		}
		if (Indentation)
		{
			output.Write("</td><td valign=\"top\"" + text + ">");
		}
		bool flag = !string.IsNullOrEmpty(NavigateUrl);
		if (flag)
		{
			output.Write("<a");
			HttpEncodingUtility.HtmlUrlAttributeEncode("href", NavigateUrl, output);
			output.Write(">");
		}
		if (!string.IsNullOrEmpty(Text))
		{
			output.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Text));
		}
		else
		{
			output.Write("&nbsp;");
		}
		base.Render(output);
		if (flag)
		{
			output.Write("</a>");
		}
		output.Write("</td></tr>");
	}
}
