using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.FeedCache;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class FollowedCountsWebPart : WebPartLoc, IDesignTimeHtmlProvider
{
	protected override void OnInit(object sender, EventArgs e)
	{
		base.OnInit(sender, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(object sender, EventArgs e)
	{
		if (!SocialUtility.CanUseSocialFeatures(SPContext.Current) || !SPSocialSwitch.IsEnabled)
		{
			((WebPart)(object)this).Hidden = true;
		}
		CssRegistration.Register("Themable/portal.css");
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			WebPartTitleTranslator.TranslateTitle((WebPart)(object)this);
		}
		((WebPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		List<FeedCacheEntityTypeCountPair> followedCountsFromThreadContext = UserProfileGlobal.GetFollowedCountsFromThreadContext();
		int? num = GetFollowedEntityCount(followedCountsFromThreadContext, FeedCacheEntityType.User);
		int? num2 = GetFollowedEntityCount(followedCountsFromThreadContext, FeedCacheEntityType.Document);
		int? num3 = GetFollowedEntityCount(followedCountsFromThreadContext, FeedCacheEntityType.Site);
		int? num4 = GetFollowedEntityCount(followedCountsFromThreadContext, FeedCacheEntityType.Tag);
		if (!num.HasValue || !num2.HasValue || !num3.HasValue || !num4.HasValue)
		{
			try
			{
				SPSocialFollowingManager sPSocialFollowingManager = new SPSocialFollowingManager();
				num3 = sPSocialFollowingManager.GetFollowedCount(SPSocialActorTypes.Sites);
				num = sPSocialFollowingManager.GetFollowedCount(SPSocialActorTypes.Users);
				num2 = sPSocialFollowingManager.GetFollowedCount(SPSocialActorTypes.Documents);
				num4 = sPSocialFollowingManager.GetFollowedCount(SPSocialActorTypes.Tags);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6902611u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[FollowedCountsWebPart] Failed to get followed counts in cache fallback mode: {0}", new object[1] { ex.Message }));
				return;
			}
		}
		writer.Write("<div id=\"" + ((Control)(object)this).ClientID + "_FollowedCounts\" class=\"ms-noList ms-profile-followedCountDiv\">");
		writer.Write("<h2 id=\"" + ((Control)(object)this).ClientID + "_FollowedCountsTitle\" class=\"ms-webpart-titleText ms-profile-followedCountTitle\">");
		writer.Write(SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:spscore,FollowedCountsWebPart_Header_Text;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID))));
		writer.Write("</h2>");
		writer.Write("<ul class=\"ms-core-listMenu-root\">");
		UserProfile userProfile = ProfilePropertyLoader.GetPageProfile(((Control)(object)this).Page);
		if (userProfile == null)
		{
			userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		}
		string hybridSpoUrl = GetHybridSpoUrl(userProfile);
		AppendFollowedCountElement(writer, num.Value, "$Resources:spscore,FollowedCountsWebPart_People_Text;", "$Resources:spscore,FollowedCountsWebPart_PeopleTooltip_Text;", "People", "MyPeople.aspx");
		AppendFollowedCountElement(writer, num2.Value, "$Resources:spscore,FollowedCountsWebPart_Documents_Text;", "$Resources:spscore,FollowedCountsWebPart_DocumentsTooltip_Text;", "Documents", SPUtility.ContextLayoutsFolder + "/MySite.aspx?MySiteRedirect=FollowedDocuments");
		AppendFollowedCountElement(writer, num3.Value, "$Resources:spscore,FollowedCountsWebPart_Sites_Text;", "$Resources:spscore,FollowedCountsWebPart_SitesTooltip_Text;", "Sites", hybridSpoUrl + SPUtility.ContextLayoutsFolder + "/" + (ServerApplication.IsSPO ? "MySite.aspx?MySiteRedirect=AllSites" : "sharepoint.aspx"));
		AppendFollowedCountElement(writer, num4.Value, "$Resources:spscore,FollowedCountsWebPart_Tags_Text;", "$Resources:spscore,FollowedCountsWebPart_TagsTooltip_Text;", "Tags", SPUtility.ContextLayoutsFolder + "/followedtags.aspx");
		writer.Write("</ul>");
		writer.Write("</div>");
		base.RenderWebPart(writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		((WebPart)this).RenderWebPart(htmlTextWriter);
		htmlTextWriter.Close();
		return stringWriter.ToString();
	}

	private static int? GetFollowedEntityCount(List<FeedCacheEntityTypeCountPair> followedCounts, FeedCacheEntityType entityType)
	{
		int? result = null;
		if (followedCounts != null)
		{
			FeedCacheEntityTypeCountPair feedCacheEntityTypeCountPair = followedCounts.Find((FeedCacheEntityTypeCountPair p) => p.EntityType == entityType);
			if (feedCacheEntityTypeCountPair != null)
			{
				result = feedCacheEntityTypeCountPair.Count;
			}
		}
		return result;
	}

	private static void AppendFollowedCountElement(HtmlTextWriter writer, int followedCount, string displayNameResource, string tooltipResource, string id, string url)
	{
		checked
		{
			string localizedString = SPUtility.GetLocalizedString(displayNameResource, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			string localizedString2 = SPUtility.GetLocalizedString(tooltipResource, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			writer.Write("<li id=\"FollowedCounts_" + id + "_ListItem\" class=\"ms-profile-followedCountListItem\">");
			writer.Write("<div id=\"FollowedCounts_" + id + "_Count\" class=\"ms-profile-followedCountValue ms-largeNumber\">");
			writer.Write("<a id=\"FollowedCounts_" + id + "_Link\" class=\"ms-subtleLink ms-profile-followedCountLink\" href=\"" + url + "\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(localizedString2) + "\">");
			writer.Write(SPHttpUtility.HtmlEncode(followedCount.ToString(CultureInfo.CurrentCulture)));
			writer.Write("</a>");
			writer.Write("</div>");
			writer.Write("<span id=\"FollowedCounts_" + id + "_Label\" class=\"ms-metadata ms-profile-followedCountLabel\">");
			writer.Write(SPHttpUtility.HtmlEncode(localizedString));
			writer.Write("</span>");
			writer.Write("</li>");
		}
	}

	private static string GetHybridSpoUrl(UserProfile profile)
	{
		if (profile != null && profile.IsPersonalSiteHybridRemote && (profile.ProfileManager.UserProfileApplicationProxy.RemotePersonalSitePages & UserProfileApplication.PersonalSitePagesRemoteStatus.SitesPage) == UserProfileApplication.PersonalSitePagesRemoteStatus.SitesPage)
		{
			return UrlUtility.EnsureTrailingSlash(profile.HybridRemotePersonalSiteHostUrl.ToString());
		}
		return string.Empty;
	}
}
