using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Microfeed;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CommunityFeedControl : Control
{
	private static readonly Dictionary<Guid, Guid> webToDiscussionListId = new Dictionary<Guid, Guid>();

	private static readonly object _idsLock = new object();

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		Page.PreRenderComplete += PagePreRenderComplete;
	}

	private void PagePreRenderComplete(object sender, EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current == null || !((Ribbon)(object)current).CommandUIVisible || !((Ribbon)(object)current).IsTabAvailable("Ribbon.EditingTools.CPEditTab"))
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("CommunityFeedControl.PagePreRenderComplete");
		try
		{
			SPContext current2 = SPContext.Current;
			Guid value;
			lock (_idsLock)
			{
				if (!webToDiscussionListId.TryGetValue(current2.Web.ID, out value))
				{
					SPList communityList = FunctionalityEnablers.GetCommunityList(current2.Web, FunctionalityEnablers.CommunityListType.DiscussionsList);
					value = ((communityList != null) ? communityList.ID : Guid.Empty);
					webToDiscussionListId[current2.Web.ID] = value;
				}
			}
			UserProfile userProfile = CommonFeedNotificationUtils.GetUserProfile(current2.Web, current2.Web.CurrentUser);
			bool flag = userProfile != null && userProfile.FeedPrivacyActivity.HasFlag(ActivitiesPrivacyOptions.DiscussionPost);
			CssRegistration.Register(CommunitiesConstants.CommunitiesCssFile);
			ScriptLink.RegisterOnDemand((Control)this, Page, "sp.ui.communityfeed.js", false);
			string text = "SP.SOD.executeFunc('sp.ui.communityfeed.js', 'SP.UI.CommunityFeed', function(){});var communityDiscussionBoardId = '" + value.ToString("N", CultureInfo.InvariantCulture) + "';var communityDiscussionPostAllowed = " + (flag ? "true" : "false") + ";var communityDiscussionMaxMentions = " + MicroBlogLimits.MaxMentionsPerReply + ";var communityDiscussionMaxTags = " + MicroBlogLimits.MaxTagsPerPost + ";";
			SPPageContentManager.RegisterStartupScript((Control)this, GetType(), "LoadCommunityFeedScripts", text);
			FeedWebPartBase.RegisterTagSuggestionScripts(Page);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
