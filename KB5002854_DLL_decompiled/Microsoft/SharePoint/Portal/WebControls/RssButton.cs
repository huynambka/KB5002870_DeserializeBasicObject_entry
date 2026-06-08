using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class RssButton : Control
{
	protected string m_strFeedTitle;

	protected string m_strFeedLink;

	protected string m_strListName = SPUtility.GetLocalizedString("$Resources:cmscore,PagesListDisplayName;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));

	protected string m_strWebUrl;

	public string ListName
	{
		get
		{
			return m_strListName;
		}
		set
		{
			m_strListName = value;
		}
	}

	public string FeedTitle
	{
		get
		{
			return m_strFeedTitle;
		}
		set
		{
			m_strFeedTitle = value;
		}
	}

	public string FeedLink
	{
		get
		{
			return m_strFeedLink;
		}
		set
		{
			m_strFeedLink = value;
		}
	}

	public string WebUrl
	{
		get
		{
			return m_strWebUrl;
		}
		set
		{
			m_strWebUrl = value;
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override void Render(HtmlTextWriter output)
	{
		try
		{
			SPWeb val = SPControl.GetContextWeb(Context);
			if (!string.IsNullOrEmpty(m_strWebUrl))
			{
				val = val.Site.OpenWeb(m_strWebUrl);
				if (val == null)
				{
					val = SPControl.GetContextWeb(Context);
				}
			}
			if (val == null || !val.Site.SyndicationEnabled || !val.SyndicationEnabled)
			{
				return;
			}
			SPList val2 = null;
			Guid empty = Guid.Empty;
			SPContext current = SPContext.Current;
			if (!string.IsNullOrEmpty(m_strListName))
			{
				val2 = val.Lists[m_strListName];
				empty = val2.ID;
			}
			else
			{
				empty = current.ListId;
			}
			if (!(Guid.Empty != empty))
			{
				return;
			}
			val2 = val.Lists[empty];
			string text = "/_layouts/images/newsrss.gif";
			string text2 = StringUtils.ConcatUrls(val.ServerRelativeUrl, "_layouts/listfeed.aspx");
			if (!string.IsNullOrEmpty(m_strFeedLink))
			{
				text2 = m_strFeedLink;
			}
			else
			{
				if (!val2.EnableSyndication)
				{
					return;
				}
				if (!string.IsNullOrEmpty(m_strWebUrl))
				{
					text2 = m_strWebUrl + "/_layouts/listfeed.aspx";
				}
			}
			output.Write("<a href=\"");
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text2, true, true)));
			output.Write("?List=");
			output.Write(SPHttpUtility.UrlKeyValueEncode(empty.ToString()));
			output.WriteLine("\"> <img src=\"" + text + "\" border=0 alt=\"" + StringResourceManager.GetString((LocStringId)7207) + "\"/></a>");
			string text3 = m_strFeedTitle;
			if (string.IsNullOrEmpty(m_strFeedTitle))
			{
				text3 = val2.Title;
			}
			output.Write("<link rel=\"alternate\" type=\"application/rss+xml\" title=\"");
			output.Write(SPHttpUtility.HtmlEncode(text3));
			output.Write("\" href=\"");
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text2, true, true)));
			if (Guid.Empty != empty)
			{
				output.Write("?List=");
				output.Write(SPHttpUtility.UrlKeyValueEncode(empty.ToString()));
			}
			output.WriteLine("\"/>");
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(946433388u, ULSCat.msoulscat_webpart_cs, ULSTraceLevel.Medium, "RssButtonRender: Caught exception." + ex.StackTrace);
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(946433389u, ULSCat.msoulscat_webpart_cs, ULSTraceLevel.Medium, "RssButtonRender: Caught exception." + ex2.StackTrace);
		}
	}
}
