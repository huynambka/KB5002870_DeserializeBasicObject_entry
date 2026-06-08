using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileStripLink : HyperLink
{
	private string m_UrlImage = string.Empty;

	private string m_Text = string.Empty;

	private string m_TimeLastModified = string.Empty;

	private int m_ImageHeight = 32;

	private int m_ImageWidth = 32;

	internal int SPImageHeight
	{
		get
		{
			return m_ImageHeight;
		}
		set
		{
			m_ImageHeight = value;
		}
	}

	internal int SPImageWidth
	{
		get
		{
			return m_ImageWidth;
		}
		set
		{
			m_ImageWidth = value;
		}
	}

	public override string ImageUrl
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_UrlImage;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_UrlImage = value ?? string.Empty;
		}
	}

	public override string Text
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_Text;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_Text = value ?? string.Empty;
		}
	}

	internal string SPTimeLastModified
	{
		get
		{
			return m_TimeLastModified;
		}
		set
		{
			m_TimeLastModified = value ?? string.Empty;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		SPMobilePageViewMode viewMode = (SPMobilePageViewMode)SPMobileUtility.GetViewMode();
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-item");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		if (!string.IsNullOrEmpty(base.NavigateUrl))
		{
			string value = SPMobileUtility.EncodePathAndQueryStrings(base.NavigateUrl);
			if (viewMode == SPMobilePageViewMode.Simple)
			{
				if (!string.IsNullOrEmpty(m_UrlImage))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
					writer.AddAttribute(HtmlTextWriterAttribute.Style, "text-decoration:none");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					RenderIcon(writer);
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-empty-td");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
				}
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-strip");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "text-decoration:none");
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			RenderFileAttributes(writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
			if (viewMode == SPMobilePageViewMode.Detail && !string.IsNullOrEmpty(m_UrlImage))
			{
				if (!string.IsNullOrEmpty(m_UrlImage))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
					writer.AddAttribute(HtmlTextWriterAttribute.Style, "text-decoration:none");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					RenderIcon(writer);
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-empty-td");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
				}
			}
		}
		else
		{
			if (!string.IsNullOrEmpty(m_UrlImage))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				RenderIcon(writer);
				writer.RenderEndTag();
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-empty-td");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.RenderEndTag();
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-strip");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			RenderFileAttributes(writer);
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderIcon(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.HtmlEncode(m_UrlImage));
		writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Width, SPImageWidth.ToString(CultureInfo.InvariantCulture));
		writer.AddAttribute(HtmlTextWriterAttribute.Height, SPImageHeight.ToString(CultureInfo.InvariantCulture));
		writer.RenderBeginTag(HtmlTextWriterTag.Img);
		writer.RenderEndTag();
	}

	private void RenderFileAttributes(HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(m_Text))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-1tier");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			if (SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue") == "rtl" && m_Text.Equals("http://"))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Dir, "ltr");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write(SPHttpUtility.HtmlEncode(m_Text));
				writer.RenderEndTag();
			}
			else
			{
				writer.Write(SPHttpUtility.HtmlEncode(m_Text));
			}
			writer.RenderEndTag();
		}
		if (!string.IsNullOrEmpty(m_TimeLastModified))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-2tier");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(m_TimeLastModified));
			writer.RenderEndTag();
		}
	}
}
