using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class ConsolidatedNewsFeedWebPart : NewsFeedWebPartBase
{
	protected override void OnPreRender(object sender, EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		base.ShowUserPicture = true;
		SPMonitoredScope val = new SPMonitoredScope("ConsolidatedNewsFeedWebPart.OnPreRender");
		try
		{
			m_EventsCollection = base.ActivityManager.GetActivitiesForMe(MaxItemsToDisplay);
			((WebPart)this).OnPreRender(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		bool fEmpty = m_EventsCollection == null || m_EventsCollection.Count <= 0;
		RenderManagementLinks(writer, fEmpty);
		base.RenderWebPart(writer);
	}

	public void CreateO14WebPart(HtmlTextWriter writer)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		base.ShowUserPicture = true;
		SPMonitoredScope val = new SPMonitoredScope("ConsolidatedNewsFeedWebPart.CreateO14WebPart");
		try
		{
			m_EventsCollection = base.ActivityManager.GetActivitiesForMe(MaxItemsToDisplay);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		bool fEmpty = m_EventsCollection == null || m_EventsCollection.Count <= 0;
		RenderManagementLinks(writer, fEmpty);
	}

	private static void RenderManagementLinks(HtmlTextWriter writer, bool fEmpty)
	{
		string text = StringResourceManager.GetString((LocStringId)8065);
		string text2 = StringResourceManager.GetString((LocStringId)8066);
		string text3 = StringResourceManager.GetString((LocStringId)8059);
		string text4 = StringResourceManager.GetString((LocStringId)8031);
		string text5 = StringResourceManager.GetString((LocStringId)8060);
		string text6 = StringResourceManager.GetString((LocStringId)8067);
		string text7 = StringResourceManager.GetString((LocStringId)8061);
		string text8 = StringResourceManager.GetString((LocStringId)8068);
		if (fEmpty)
		{
			writer.Write("<div class=\"ms-newsfeedheader\">");
			writer.Write(SPHttpUtility.HtmlEncode(text));
			writer.Write("</div><div class=\"ms-newsfeedheader2\">");
			writer.Write(SPHttpUtility.HtmlEncode(text2));
			writer.Write("</div>");
		}
		writer.Write("<div class=\"ms-newsfeedlinksection\">");
		writer.Write("<div>");
		writer.Write("<div class=\"ms-newsfeedlink\"><a title=\"" + HttpEncodingUtility.HtmlAttributeEncode(text4) + "\" href=\"");
		writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(UserProfileGlobal.GetMySitePortalLayoutsUrl(ProfileLoader.GetProfileLoader().GetUserProfile(), "MyContactLinks.aspx"))));
		writer.Write("\">" + SPHttpUtility.HtmlEncode(text3) + "</a></div>");
		if (fEmpty)
		{
			writer.Write("<div class=\"ms-newsfeedlinkdesc\">" + SPHttpUtility.HtmlEncode(text4) + "</div>");
		}
		writer.Write("</div>");
		string editProfileUrl = UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current, null, "Preferences");
		writer.Write("<div>");
		writer.Write("<div class=\"ms-newsfeedlink\"><a title=\"" + HttpEncodingUtility.HtmlAttributeEncode(text6) + "\" href=\"");
		writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(editProfileUrl)));
		writer.Write("\">" + SPHttpUtility.HtmlEncode(text5) + "</a></div>");
		if (fEmpty)
		{
			writer.Write("<div class=\"ms-newsfeedlinkdesc\">" + SPHttpUtility.HtmlEncode(text6) + "</div>");
		}
		writer.Write("</div>");
		writer.Write("<div>");
		writer.Write("<div class=\"ms-newsfeedlink\"><a title=\"" + HttpEncodingUtility.HtmlAttributeEncode(text8) + "\" href=\"");
		writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(editProfileUrl)));
		writer.Write("\">" + SPHttpUtility.HtmlEncode(text7) + "</a></div>");
		if (fEmpty)
		{
			writer.Write("<div class=\"ms-newsfeedlinkdesc\">" + SPHttpUtility.HtmlEncode(text8) + "</div>");
		}
		writer.Write("</div>");
		writer.Write("</div>");
	}
}
