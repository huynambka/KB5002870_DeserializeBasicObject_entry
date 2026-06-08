using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SharingCenterWebPart : WebPart, IDesignTimeHtmlProvider
{
	private const string DocumentsIcon = "/_layouts/images/mysiteSCDocs.png";

	private const string PicturesIcon = "/_layouts/images/mysiteSCPics.png";

	private const string BlogIcon = "/_layouts/images/mysiteSCPosts.png";

	internal static string CreateBlogUrl => ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "MySite.aspx") + "?Blog=1";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
		if (((Control)(object)this).Page is IPersonalPage { PersonalSite: not null })
		{
			CssRegistration.Register("Themable/portal.css");
			if (SearchCommon.IsIEBelow7(((Control)(object)this).Page.Request.Browser))
			{
				ScriptLink.Register(((Control)(object)this).Page, "portal.js", false, true);
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), ((Control)(object)this).ClientID, "MySite_FixupPNGs('" + ((Control)(object)this).ClientID + "');");
			}
		}
		else
		{
			((WebPart)(object)this).Hidden = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		htmlTextWriter.Write("<table class=\"ms-my-sharingCenter\" cellpadding=\"0\" cellspacing=\"0\" id=\"");
		htmlTextWriter.Write(((Control)(object)this).ClientID);
		htmlTextWriter.Write("\">\n<tr>\n");
		WriteIconCell(htmlTextWriter, "/_layouts/images/mysiteSCDocs.png", WCUtil.Text((LocStringId)4454), 0, null);
		WriteSpacer(htmlTextWriter);
		WriteIconCell(htmlTextWriter, "/_layouts/images/mysiteSCPics.png", WCUtil.Text((LocStringId)4451), 0, null);
		WriteSpacer(htmlTextWriter);
		WriteIconCell(htmlTextWriter, "/_layouts/images/mysiteSCPosts.png", WCUtil.Text((LocStringId)6974), 0, null);
		htmlTextWriter.Write("</tr>\n");
		htmlTextWriter.Write("</table>\n");
		htmlTextWriter.Close();
		return stringWriter.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (((WebPart)(object)this).Hidden)
		{
			return;
		}
		IPersonalPage personalPage = ((Control)(object)this).Page as IPersonalPage;
		if (personalPage == null && !SPContext.Current.IsDesignTime)
		{
			output.Write("<div class=\"ms-error\">");
			output.Write(WCUtil.Text((LocStringId)4470));
			output.Write("</div>\n");
			return;
		}
		SPList val = null;
		SPList val2 = null;
		SPList val3 = null;
		bool flag = !SPContext.Current.IsDesignTime && personalPage.MyProfile != null && personalPage.Profile.ID == personalPage.MyProfile.ID;
		val = GetList(personalPage, (SPListTemplateType)101, (LocStringId)4454);
		val2 = GetList(personalPage, (SPListTemplateType)109, (LocStringId)4451);
		val3 = GetBlogList(personalPage, out var blogWeb);
		try
		{
			output.Write("<table class=\"ms-my-sharingCenter\" cellpadding=\"0\" cellspacing=\"0\" id=\"");
			output.Write(((Control)(object)this).ClientID);
			output.Write("\">\n<tr>\n");
			WriteIconCell(output, "/_layouts/images/mysiteSCDocs.png", val);
			WriteSpacer(output);
			WriteIconCell(output, "/_layouts/images/mysiteSCPics.png", val2);
			WriteSpacer(output);
			if (val3 != null)
			{
				WriteIconCell(output, "/_layouts/images/mysiteSCPosts.png", WCUtil.Text((LocStringId)6974), flag ? val3.ItemCount : ((SPBaseCollection)val3.GetItems(val3.DefaultView)).Count, blogWeb.Url);
			}
			else
			{
				WriteIconCell(output, "/_layouts/images/mysiteSCPosts.png", WCUtil.Text((LocStringId)6974), 0, flag ? CreateBlogUrl : null);
			}
			output.Write("</tr>\n");
			if (flag)
			{
				output.Write("<tr>\n");
				WriteLinkCell(output, (LocStringId)6979, val);
				WriteSpacer(output);
				WriteLinkCell(output, (LocStringId)6980, val2);
				WriteSpacer(output);
				WriteLinkCell(output, (LocStringId)6981, CreateBlogUrl);
				output.Write("</tr>\n");
			}
			output.Write("</table>\n");
		}
		finally
		{
			if (blogWeb != null)
			{
				blogWeb.Dispose();
			}
		}
	}

	internal static SPList GetBlogList(IPersonalPage page, out SPWeb blogWeb)
	{
		if (page != null)
		{
			return GetBlogList(page.PersonalSite, out blogWeb);
		}
		blogWeb = null;
		return null;
	}

	internal static string GetBlogPostUrl(SPList blogList)
	{
		return UrlUtility.EnsureNoTrailingSlash(blogList.RootFolder.ServerRelativeUrl) + "/NewPost.aspx?Source=" + HttpUtility.UrlEncode(SPAlternateUrl.ContextUri.ToString());
	}

	private static SPList GetList(IPersonalPage page, SPListTemplateType template, LocStringId titleId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (page != null)
		{
			return GetList(page.PersonalWeb, template, titleId);
		}
		return null;
	}

	private static void WriteIconCell(HtmlTextWriter output, string icon, SPList list)
	{
		WriteIconCell(output, icon, (list == null) ? string.Empty : list.Title, (list != null) ? list.ItemCount : 0, (list == null) ? null : list.DefaultViewUrl);
	}

	private static void WriteIconCell(HtmlTextWriter output, string icon, string title, int count, string url)
	{
		output.Write("<td class=\"ms-linkCell ms-topCell\">");
		if (url != null)
		{
			output.Write("<a href=\"" + HttpUtility.HtmlAttributeEncode(url) + "\">");
		}
		output.Write(SPHttpUtility.HtmlEncode(title));
		output.Write(" (");
		output.Write(count.ToString(CultureInfo.CurrentCulture));
		output.Write(")");
		if (url != null)
		{
			output.Write("</a>");
		}
		output.Write("</td>\n");
	}

	private static void WriteLinkCell(HtmlTextWriter output, LocStringId textId, SPList list)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		string url = ((list == null) ? null : (UrlUtility.EnsureNoTrailingSlash(list.ParentWebUrl) + "/_layouts/Upload.aspx?List=" + HttpUtility.UrlEncode(list.ID.ToString()) + "&Source=" + HttpUtility.UrlEncode(SPAlternateUrl.ContextUri.ToString())));
		WriteLinkCell(output, textId, url);
	}

	private static void WriteLinkCell(HtmlTextWriter output, LocStringId textId, string url)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		output.Write("<td class=\"ms-linkCell ms-bottomCell\" >");
		if (url != null)
		{
			output.Write("<img src=\"/_layouts/images/rect.gif\" alt=\"\" /> ");
			output.Write("<a href=\"" + HttpUtility.HtmlAttributeEncode(url) + "\">");
			output.Write(WCUtil.Text(textId));
			output.Write("</a>");
		}
		output.Write("</td>\n");
	}

	private static void WriteSpacer(HtmlTextWriter output)
	{
		output.Write("<td><img class=\"ms-cellSpacing\" src=\"/_layouts/images/blank.gif\" alt=\"\" /></td>\n");
	}

	internal static SPList GetBlogList(SPSite personalSite, out SPWeb blogWeb)
	{
		if (personalSite != null)
		{
			string text = ((StringDictionary)(object)personalSite.RootWeb.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:BlogWebId"];
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					blogWeb = personalSite.OpenWeb(new Guid(text));
					return BlogViewUtility.GetList(blogWeb, (SPListTemplateType)301);
				}
				catch (FileNotFoundException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
		blogWeb = null;
		return null;
	}

	internal static SPList GetList(SPWeb personalWeb, SPListTemplateType template, LocStringId titleId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SPList val = null;
		if (personalWeb != null)
		{
			string text = WCUtil.Text(htmlEncode: false, titleId);
			try
			{
				foreach (SPList item in (SPBaseCollection)personalWeb.Lists)
				{
					SPList val2 = item;
					if (val2.BaseTemplate == template && (val2.Title.Equals(text, StringComparison.OrdinalIgnoreCase) || val == null) && !((SPSecurableObject)val2).HasUniqueRoleAssignments && val2.OnQuickLaunch)
					{
						val = val2;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667904632u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SharingCenterWebPart.GetList exception for list {0} : {1}.", text, ex.ToString());
			}
		}
		return val;
	}
}
