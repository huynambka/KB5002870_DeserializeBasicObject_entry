using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SocialRecentItemControl : WebControl
{
	private int Count = 3;

	private Uri m_MySiteHostUrl;

	private Uri m_url;

	private string m_title;

	private object[] m_Items;

	public Uri Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	private string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		m_url = SocialItemUrlNormalizer.GetPageUri(Context);
		try
		{
			GetRecentItems();
		}
		catch
		{
			Visible = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		string mySitePortalUrl = proxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, SPServiceContext.Current);
		if (!string.IsNullOrEmpty(mySitePortalUrl))
		{
			m_MySiteHostUrl = new Uri(mySitePortalUrl);
		}
		if (Title == null)
		{
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "Title");
			if (!string.IsNullOrEmpty(value))
			{
				Title = value;
			}
		}
		base.OnInit(e);
	}

	private void GetRecentItems()
	{
		SocialRecentItems socialRecentItems = new SocialRecentItems(m_url);
		m_Items = socialRecentItems.GetItems(Count);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		writer.Write("<div class=\"ms-socialDataFrameContents\">");
		writer.Write("<table class=\"ms-socialDataFrameContents\">");
		if (m_Items.Length > 0)
		{
			writer.Write("<tr><td class=\"ms-socialStandardheader\" title='" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7750)) + "'>");
			writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6976)));
			writer.Write("</td></tr>");
		}
		for (int i = 0; i < m_Items.Length && Count > i; i = checked(i + 1))
		{
			object obj = m_Items[i];
			if (obj is SocialTag item)
			{
				RenderTag(writer, item);
			}
			else if (obj is SocialComment item2)
			{
				RenderComment(writer, item2);
			}
		}
		writer.Write("</table>");
		writer.Write("</div>");
	}

	private void RenderTag(HtmlTextWriter writer, SocialTag item)
	{
		string text;
		string text2;
		string text3;
		if (null != m_MySiteHostUrl)
		{
			text = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(SocialUIHelper.CreateTagProfileUrl(m_MySiteHostUrl, item.Term.Id).AbsoluteUri));
			text2 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(item.Owner.PublicUrl.ToString()));
			text3 = (SocialUIHelper.IsExternalSite(Page) ? "javascript:window.open(this.href);return false;" : "javascript:parent.location.href=this.href;return false;");
		}
		else
		{
			text = string.Empty;
			text2 = string.Empty;
			text3 = "javascript:return false;";
		}
		string text4 = item.Term.Name;
		if (text4.Length > 20)
		{
			text4 = text4.Substring(0, 20) + "...";
		}
		string text5 = "<span>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7759)) + "</span>";
		string text6 = string.Format(CultureInfo.InvariantCulture, "<a href='{0}' onclick='{1}'>{2}</a>", new object[3]
		{
			text2,
			text3,
			SPHttpUtility.HtmlEncode((string)item.Owner["PreferredName"].Value)
		});
		string text7 = string.Format(CultureInfo.InvariantCulture, "<a title='{0}' href='{1}' onclick='{2}'>{3}</a>", HttpEncodingUtility.HtmlAttributeEncode(item.Term.Name), text, text3, text4);
		string format = StringResourceManager.GetString((LocStringId)7758);
		string value = string.Format(CultureInfo.InvariantCulture, format, text6, text5, text7, SPHttpUtility.HtmlEncode(SPUtility.FormatDate(SPContext.Current.Web, item.LastModifiedTime, (SPDateFormat)1)));
		writer.Write("<tr><td valign=\"middle\">");
		if (!string.IsNullOrEmpty(SocialUIHelper.GetImage(item)))
		{
			string text8 = HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7800));
			writer.Write("<img style=\"padding:0px 5px 0px 0px;width:16px;height:16px;vertical-align:middle;\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode("/_layouts/images/" + SocialUIHelper.GetImage(item))) + "\" " + string.Format(CultureInfo.InvariantCulture, "alt=\"{0}\" title=\"{0}\"", new object[1] { text8 }) + "/>");
		}
		writer.Write(value);
		writer.Write("</td></tr>");
	}

	private void RenderComment(HtmlTextWriter writer, SocialComment item)
	{
		string text;
		string text2;
		if (null != m_MySiteHostUrl)
		{
			text = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(item.Owner.PublicUrl.ToString()));
			text2 = (SocialUIHelper.IsExternalSite(Page) ? "javascript:window.open(this.href);return false;" : "javascript:parent.location.href=this.href;return false;");
		}
		else
		{
			text = string.Empty;
			text2 = "javascript:return false;";
		}
		string comment = item.Comment;
		Regex regex = new Regex("<.*?>", RegexOptions.Singleline);
		comment = (string.IsNullOrEmpty(comment) ? null : regex.Replace(comment, ""));
		if (comment.Length > 30)
		{
			comment = comment.Substring(0, 30) + "...";
		}
		string text3 = "<span>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7760)) + "</span>";
		string text4 = string.Format(CultureInfo.InvariantCulture, "<a href='{0}' onclick='{1}'>{2}</a>", new object[3]
		{
			text,
			text2,
			SPHttpUtility.HtmlEncode((string)item.Owner["PreferredName"].Value)
		});
		string format = StringResourceManager.GetString((LocStringId)7757);
		string value = string.Format(CultureInfo.InvariantCulture, format, text4, text3, comment, SPHttpUtility.HtmlEncode(SPUtility.FormatDate(SPContext.Current.Web, item.LastModifiedTime, (SPDateFormat)1)));
		writer.Write("<tr><td style=\"valign:middle;\">");
		if (!string.IsNullOrEmpty(SocialUIHelper.GetImage(item)))
		{
			string text5 = HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7801));
			writer.Write("<img style=\"padding:0px 5px 0px 0px;width:16px;height:16px;vertical-align:middle;\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode("/_layouts/images/" + SocialUIHelper.GetImage(item))) + "\" " + string.Format(CultureInfo.InvariantCulture, "alt=\"{0}\" title=\"{0}\"", new object[1] { text5 }) + "/>");
		}
		writer.Write(value);
		writer.Write("</td></tr>");
	}
}
