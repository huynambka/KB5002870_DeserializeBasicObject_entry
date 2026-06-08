using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.SiteData;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MiddlePageSection : Control
{
	public string TitleID;

	public LocStringId ChangePageLayoutLocId = (LocStringId)3975;

	public string BreadcrumbSeparatorText = StringResourceManager.GetString((LocStringId)5316);

	internal bool m_bTemplateMode;

	private PageInfo m_pi;

	public bool ShowLinks = true;

	public string Title
	{
		get
		{
			object obj = ViewState["Title"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Title"] = value;
		}
	}

	public LocStringId TitleLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TitleLocId"];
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
			ViewState["TitleLocId"] = value;
			Title = StringResourceManager.GetString(value);
		}
	}

	public int TitleLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TitleLocId;
		}
		set
		{
			TitleLocId = (LocStringId)value;
		}
	}

	public string SubTitle
	{
		get
		{
			object obj = ViewState["SubTitle"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["SubTitle"] = value;
		}
	}

	public LocStringId SubTitleLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["SubTitleLocId"];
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
			ViewState["SubTitleLocId"] = value;
			SubTitle = StringResourceManager.GetString(value);
		}
	}

	public int SubTitleLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)SubTitleLocId;
		}
		set
		{
			SubTitleLocId = (LocStringId)value;
		}
	}

	public string ImageUrl
	{
		get
		{
			object obj = ViewState["ImageUrl"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			if (!SPUrlUtility.IsProtocolAllowed(value))
			{
				UriFormatException ex = new UriFormatException("Invalid URI: URI does not have valid protocol.");
				if (PortalLog.ShouldLog(PortalLogLevel.Critical))
				{
					PortalLog.LogString(string.Format(CultureInfo.InvariantCulture, "Throwing exception while trying to Validate URL: {0}: " + ex.ToString(), new object[1] { value }));
				}
			}
			else
			{
				ViewState["ImageUrl"] = value;
			}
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

	public string BreadcrumbSeparatorImageUrl
	{
		get
		{
			object obj = ViewState["BreadcrumbSeparatorImageUrl"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			if (!SPUrlUtility.IsProtocolAllowed(value))
			{
				UriFormatException ex = new UriFormatException("Invalid URI: URI does not have valid protocol.");
				if (PortalLog.ShouldLog(PortalLogLevel.Critical))
				{
					PortalLog.LogString(string.Format(CultureInfo.InvariantCulture, "Throwing exception while trying to Validate URL: {0}: " + ex.ToString(), new object[1] { value }));
				}
			}
			else
			{
				ViewState["BreadcrumbSeparatorImageUrl"] = value;
			}
		}
	}

	public string BreadcrumbSeparatorImageUrlFileName
	{
		get
		{
			object obj = ViewState["BreadcrumbSeparatorImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["BreadcrumbSeparatorImageUrlFileName"] = value;
			BreadcrumbSeparatorImageUrlFileContext = BreadcrumbSeparatorImageUrlFileContext;
		}
	}

	public ResourceFileContext BreadcrumbSeparatorImageUrlFileContext
	{
		get
		{
			object obj = ViewState["BreadcrumbSeparatorImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["BreadcrumbSeparatorImageUrlFileContext"] = value;
			if (BreadcrumbSeparatorImageUrlFileName != null && BreadcrumbSeparatorImageUrlFileName.Length > 0)
			{
				BreadcrumbSeparatorImageUrl = ResourceFilePath.GetResourceFileUrl(value, BreadcrumbSeparatorImageUrlFileName);
			}
			else
			{
				BreadcrumbSeparatorImageUrl = string.Empty;
			}
		}
	}

	private bool m_fTitleDefined
	{
		get
		{
			if (Title != null)
			{
				return Title.Length > 0;
			}
			return false;
		}
	}

	public MiddlePageSection()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		base.Load += OnLoad;
	}

	private void OnLoad(object sender, EventArgs e)
	{
		if (!m_fTitleDefined)
		{
			m_pi = PageInfo.GetPageInfo();
			if (m_pi.CategoryId == Guid.Empty)
			{
				m_bTemplateMode = true;
			}
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		bool flag = false;
		bool flag2 = false;
		if (BreadcrumbSeparatorText != null && BreadcrumbSeparatorText.Length > 0)
		{
			flag2 = true;
		}
		if (BreadcrumbSeparatorImageUrl != null && BreadcrumbSeparatorImageUrl.Length > 0)
		{
			flag2 = false;
			flag = true;
		}
		bool flag3 = true;
		output.Write("<table width=\"100%\" height=\"100%\" cellspacing='0' cellpadding='0'>");
		output.Write("<tr>");
		output.Write("<td ");
		HttpEncodingUtility.HtmlAttributeEncode("align", SiteInfo.GetLeftAlignValue(), output);
		output.Write("valign=\"top\" class=\"ms-pageidi\"><img alt=\"\"");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ImageUrl.ToString(), output);
		output.Write("/><img height=\"1px\" width=\"125px\" alt=\"\"");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.GetGlobalOrOtherUrl("trans.gif", ResourceFileContext.GlobalAdminImage, ResourceFileContext.SharedImage), output);
		output.Write("/></td>");
		output.Write("<td class='ms-colspace'>&nbsp;</td>");
		output.Write("<td valign=\"top\"><table cellspacing='0' cellpadding='0' border='0' width=\"100%\"><tr>");
		string titleAreaText = GetTitleAreaText();
		if (titleAreaText != null && titleAreaText.Length > 0)
		{
			flag3 = false;
		}
		output.Write("<td><table width=\"100%\" class=\"ms-pageidtapt\" cellspacing='0' cellpadding='0' border='0'><tr><td nowrap ");
		HttpEncodingUtility.HtmlAttributeEncode("align", SiteInfo.GetLeftAlignValue(), output);
		output.Write(" valign=\"top\" class=\"ms-titlearea  ms-pageidta\">");
		SPHttpUtility.HtmlEncode(titleAreaText, (TextWriter)output);
		foreach (Control control4 in Controls)
		{
			if (!(control4 is BreadcrumbPathElement) || !control4.Visible)
			{
				continue;
			}
			if (!flag3)
			{
				if (flag)
				{
					output.Write(" <img alt=\"\"");
					HttpEncodingUtility.HtmlUrlAttributeEncode("src", BreadcrumbSeparatorImageUrl, output);
					output.Write("/> ");
				}
				else if (flag2)
				{
					output.Write(" ");
					SPHttpUtility.HtmlEncode(BreadcrumbSeparatorText, (TextWriter)output);
					output.Write(" ");
				}
			}
			control4.RenderControl(output);
			flag3 = false;
		}
		output.Write("</td></tr><tr><td nowrap ");
		if (TitleID != null && TitleID.Trim().Length > 0)
		{
			HttpEncodingUtility.HtmlAttributeEncode("id", TitleID, output);
		}
		HttpEncodingUtility.HtmlAttributeEncode("align", SiteInfo.GetLeftAlignValue(), output);
		output.Write(" valign=\"top\" class=\"ms-pagetitle ms-pageidpt\">");
		SPHttpUtility.HtmlEncode(GetPageTitleText(), (TextWriter)output);
		output.Write("</td></tr></table></td>");
		output.Write("<td class=\"ms-pageidr\" ");
		HttpEncodingUtility.HtmlAttributeEncode("align", SiteInfo.GetRightAlignValue(), output);
		output.Write(" valign=\"top\" width=\"100%\" rowspan=\"2\">");
		foreach (Control control5 in Controls)
		{
			if (!(control5 is MiddlePageSectionLink) && !(control5 is BreadcrumbPathElement))
			{
				control5.RenderControl(output);
			}
		}
		if (ShowLinks)
		{
			output.Write("<div class=\"ms-propertysheet\" style=\"padding-right:20\">");
			flag3 = true;
			foreach (Control control6 in Controls)
			{
				if (control6 is MiddlePageSectionLink)
				{
					if (flag3)
					{
						flag3 = false;
					}
					else
					{
						output.Write("&nbsp;|&nbsp;");
					}
					control6.RenderControl(output);
				}
			}
			if (!m_fTitleDefined)
			{
				if (!flag3)
				{
					output.Write("&nbsp;|&nbsp;");
				}
				RenderLinks(output);
			}
			output.Write("</div>");
		}
		output.Write("</td></tr></table></td>");
		output.Write("</tr>");
		output.Write("<tr><td height=\"1\" class=\"ms-titlearealine\" colspan=\"3\"></td></tr>");
	}

	private string GetTitleAreaText()
	{
		if (SubTitle != null && SubTitle.Length > 0)
		{
			return SubTitle;
		}
		if (PageContext.ServerAdminPage != PageInfo.GetPageInfo().PageContext)
		{
			SiteInfo siteInfo = SiteInfo.GetSiteInfo();
			if (siteInfo != null)
			{
				return siteInfo.SiteTitle;
			}
		}
		return string.Empty;
	}

	private string GetPageTitleText()
	{
		if (m_fTitleDefined)
		{
			return Title;
		}
		if (m_bTemplateMode)
		{
			string currentDocument = PageInfo.GetPageInfo().CurrentDocument;
			return StringResourceManager.GetString((LocStringId)5077) + ": " + currentDocument;
		}
		string empty = string.Empty;
		try
		{
			Guid categoryId = m_pi.CategoryId;
			string serverRelativeUrlFromWebId = SPSCategoryUtil.GetServerRelativeUrlFromWebId(categoryId);
			PortalSiteMapProvider webSiteMapProvider = PortalSiteMapProvider.WebSiteMapProvider;
			PortalSiteMapNode val = null;
			val = (PortalSiteMapNode)((serverRelativeUrlFromWebId == null) ? /*isinst with value type is only supported in some contexts*/: /*isinst with value type is only supported in some contexts*/);
			empty = ((val == null) ? StringResourceManager.GetString((LocStringId)5447) : ((SiteMapNode)(object)val).Title);
		}
		catch (Exception inner)
		{
			AreaNotExistException ex = new AreaNotExistException(StringResourceManager.GetString((LocStringId)5447), Guid.Empty, inner);
			ULS.SendExceptionTag(930115948u, ULSCat.msoulscat_SPS_WebParts, ex, "Exception thrown while reading page title in MiddlePageSection control.");
			empty = StringResourceManager.GetString((LocStringId)5447);
		}
		if (m_pi.IsInEditMode)
		{
			empty = StringResourceManager.GetString((LocStringId)2120) + empty;
		}
		return empty;
	}

	private void RenderLinks(HtmlTextWriter output)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if ((m_pi.IsInEditMode || m_bTemplateMode) && LocControlsHelper.ShouldShowSettingsDropDown(Page))
		{
			SettingsLink val = new SettingsLink();
			Controls.Add((Control)(object)val);
			((Control)(object)val).RenderControl(output);
			Controls.Remove((Control)(object)val);
		}
	}
}
