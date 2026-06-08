using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Microfeed;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public abstract class FeedWebPartBase : WebPartLoc, IDesignTimeHtmlProvider
{
	protected UserProfile m_OwnerProfile;

	protected UserProfile m_CurrentUserProfile;

	protected string m_threadViewId;

	private PageImpressionWebPart _loggingWebPart;

	protected SPSocialFeed InitialFeed { get; set; }

	protected SPSocialThread Thread { get; set; }

	protected SPSocialActor[] SitesFollowed { get; set; }

	protected SPSocialActor CurrentUser { get; set; }

	protected int MaxPostLength { get; set; }

	protected string ErrorString { get; set; }

	protected int StatusCode { get; set; }

	protected int UnreadMentionCount { get; set; }

	private bool IsFeedActivityPublic { get; set; }

	protected bool ShowPostBox { get; set; }

	protected bool HasWritePermission { get; set; }

	protected string DisplayName { get; set; }

	protected Dictionary<string, string> FallbackSitesNameUrlPairs { get; set; }

	protected Dictionary<string, string> FallbackUsersNameUrlPairs { get; set; }

	protected bool IsFallbackModeOn { get; set; }

	protected UserProfile OwnerProfile
	{
		get
		{
			if (m_OwnerProfile == null)
			{
				try
				{
					m_OwnerProfile = ProfilePropertyLoader.GetPageProfile(((Control)(object)this).Page);
					if (m_OwnerProfile == null)
					{
						m_OwnerProfile = CurrentUserProfile;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2421279u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Unable to access UPA: {0}.", ex);
					return null;
				}
			}
			return m_OwnerProfile;
		}
	}

	protected UserProfile CurrentUserProfile
	{
		get
		{
			if (m_CurrentUserProfile == null)
			{
				try
				{
					ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
					profileLoader.LoadFullProfile = true;
					m_CurrentUserProfile = profileLoader.GetUserProfile();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2421280u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Unable to access UPA: {0}.", ex);
					return null;
				}
			}
			return m_CurrentUserProfile;
		}
	}

	protected string ThreadViewThreadId
	{
		get
		{
			if (m_threadViewId == null)
			{
				string text = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ThreadID");
				if (string.IsNullOrEmpty(text))
				{
					string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "rootpostid");
					string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "rootpostauthorid");
					if (!string.IsNullOrEmpty(value2) && !string.IsNullOrEmpty(value))
					{
						text = value2 + ";" + value;
					}
				}
				m_threadViewId = text;
			}
			return m_threadViewId;
		}
	}

	protected override bool OverflowAuto => true;

	protected override void OnInit(object sender, EventArgs e)
	{
		FallbackSitesNameUrlPairs = null;
		FallbackUsersNameUrlPairs = null;
		ShowPostBox = false;
		HasWritePermission = true;
		DisplayName = "";
		MaxPostLength = 0;
		RegisterWebPartForLogging();
		base.OnInit(sender, e);
	}

	internal void RegisterWebPartForLogging()
	{
		if (PageImpressionManager.IsLoggingEnabled())
		{
			PageImpressionManager current = PageImpressionManager.GetCurrent(((Control)(object)this).Page);
			if (current != null)
			{
				_loggingWebPart = current.AddWebPart((WebPart)(object)this);
			}
		}
	}

	protected void RegisterScripts()
	{
		ScriptLink.EnableScriptGlobalization = true;
		if (((WebPart)(object)this).WebPartManager == null || ((WebPart)(object)this).WebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.UI.Microfeed.js", false, true);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.DateTimeUtil.js", false, true);
			RegisterTagSuggestionScripts(((Control)(object)this).Page);
			RegisterAdditionalScripts();
		}
	}

	protected void RegisterScriptsOnDemand()
	{
		ScriptLink.EnableScriptGlobalization = true;
		if (((WebPart)(object)this).WebPartManager == null || ((WebPart)(object)this).WebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Microfeed.js", false);
			RegisterAdditionalScripts();
		}
	}

	private void RegisterAdditionalScripts()
	{
		CssRegistration.Register("Themable/portal.css");
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "sp.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "clienttemplates.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.DateTimeUtil.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.Ribbon.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "followingcommon.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.WorkManagement.js", false);
	}

	internal static void RegisterTagSuggestionScripts(Page page)
	{
		CssRegistration.Register("WebTaggingUI.css");
		ScriptLink.RegisterOnDemand(page, "ScriptForWebTaggingUI.js", false);
		SPPageContentManager.RegisterStartupScript(page, page.GetType(), "__TagSuggestionScript__", "SP.SOD.executeFunc('ScriptForWebTaggingUI.js', 'Microsoft.SharePoint.Taxonomy.ScriptForWebTaggingUI', null);");
	}

	protected void SetUpInitialData(bool isSiteFeed, string siteId)
	{
		try
		{
			ErrorString = "";
			StatusCode = -1;
			InitialFeed = null;
			CurrentUser = null;
			SPSocialFeedManager sPSocialFeedManager;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteFeedRTsReduction))
			{
				sPSocialFeedManager = new SPSocialFeedManager(!isSiteFeed || IsThreadViewPage());
				CurrentUser = sPSocialFeedManager.Owner;
				if (!isSiteFeed)
				{
					IsFeedActivityPublic = CurrentUserProfile.FeedPrivacyActivity.HasFlag(ActivitiesPrivacyOptions.All);
				}
			}
			else
			{
				if (CurrentUserProfile == null)
				{
					return;
				}
				sPSocialFeedManager = new SPSocialFeedManager(CurrentUserProfile, SPServiceContext.Current);
				CurrentUser = sPSocialFeedManager.Owner;
				IsFeedActivityPublic = CurrentUserProfile.FeedPrivacyActivity.HasFlag(ActivitiesPrivacyOptions.All);
			}
			if (IsThreadViewPage())
			{
				Thread = sPSocialFeedManager.GetFullThread(ThreadViewThreadId);
			}
			else
			{
				string text = siteId;
				if ((text == null || text.Length == 0) && OwnerProfile != null)
				{
					text = OwnerProfile.AccountName;
				}
				if (text == null || text.Length == 0)
				{
					return;
				}
				SPSocialFeedOptions sPSocialFeedOptions = new SPSocialFeedOptions();
				sPSocialFeedOptions.MaxThreadCount = 10;
				sPSocialFeedOptions.SortOrder = SPSocialFeedSortOrder.ByModifiedTime;
				SPSocialFeed sPSocialFeed = (InitialFeed = sPSocialFeedManager.GetFeedFor(text, sPSocialFeedOptions));
				if (isSiteFeed)
				{
					try
					{
						HasWritePermission = sPSocialFeed.IsWritableByCurrentUser;
						if (ShowPostBox)
						{
							ShowPostBox = HasWritePermission;
						}
					}
					catch
					{
						HasWritePermission = false;
					}
				}
			}
			if ((PartOfWarningPersonalSiteNotFoundCanCreateFamily(sPSocialFeedManager.Owner.Status) || sPSocialFeedManager.Owner.Status == SPSocialStatusCode.CannotCreatePersonalSite) && (!isSiteFeed || !IsLimitedAccessUser()))
			{
				StatusCode = (int)sPSocialFeedManager.Owner.Status;
			}
		}
		catch (SPSocialException ex)
		{
			StatusCode = ((SPException)ex).ErrorCode;
			ErrorString = ((Exception)(object)ex).Message;
		}
		catch (Exception ex2)
		{
			ErrorString = ex2.Message;
		}
	}

	internal bool IsLimitedAccessUser()
	{
		if (CurrentUserProfile != null)
		{
			return !CurrentUserProfile.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Social);
		}
		return false;
	}

	internal static bool PartOfWarningPersonalSiteNotFoundCanCreateFamily(SPSocialStatusCode statusCode)
	{
		if (statusCode != SPSocialStatusCode.PersonalSiteNotFound && statusCode != SPSocialStatusCode.FailedToCreatePersonalSite)
		{
			return statusCode == SPSocialStatusCode.NotAuthorizedToCreatePersonalSite;
		}
		return true;
	}

	internal void RegisterStartupScriptForPersistentFeed(bool isSiteFeed, string siteId)
	{
		string text = null;
		text = ((!isSiteFeed || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteFeedRTsReduction)) ? ((OwnerProfile != null) ? SPHttpUtility.EcmaScriptStringLiteralEncode(OwnerProfile.AccountName) : "") : "");
		string text2 = "SP.SOD.executeFunc('SP.UI.Microfeed.js', 'SP.UI.MicroFeed.SPMicroFeed.initializePublishedFeed', function() { SP.UI.MicroFeed.SPMicroFeed.initializePublishedFeed(\r\n                                '" + text + "',\r\n                                '" + SPHttpUtility.EcmaScriptStringLiteralEncode(DisplayName) + "',\r\n                                '" + ((!isSiteFeed) ? SPHttpUtility.EcmaScriptStringLiteralEncode(UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current)) : "") + "',\r\n                                '" + ((!isSiteFeed) ? SPHttpUtility.EcmaScriptStringLiteralEncode(GetChangePhotoUrl()) : "") + "',\r\n                                " + ShowPostBox.ToString().ToLower(CultureInfo.InvariantCulture) + ",\r\n                                " + isSiteFeed.ToString().ToLower(CultureInfo.InvariantCulture) + ",\r\n                                '" + SPHttpUtility.EcmaScriptStringLiteralEncode(siteId) + "',\r\n                                " + HasWritePermission.ToString().ToLower(CultureInfo.InvariantCulture) + ");});";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__MicroFeedWebpartScript__", text2);
	}

	internal void RegisterStartupScriptForConsolidatedFeed()
	{
		string text = "SP.SOD.executeFunc('SP.UI.Microfeed.js', 'SP.UI.MicroFeed.SPMicroFeed.initializeWhatsNew', function() { SP.UI.MicroFeed.SPMicroFeed.initializeWhatsNew(\r\n                                '" + SPHttpUtility.EcmaScriptStringLiteralEncode(UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current)) + "',\r\n                                '" + SPHttpUtility.EcmaScriptStringLiteralEncode(GetChangePhotoUrl()) + "'," + (ShowPostBox ? "true" : "false") + ");});";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__MicroFeedWebpartScript__", text);
	}

	private static string GetChangePhotoUrl()
	{
		return SPContext.Current.Site.Url + "/" + SPUtility.ContextLayoutsFolder + "/changephoto.aspx?Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.ToString());
	}

	private static void AddPostToPageImpression(PageImpressionList list, SPSocialPost post, SPSocialThread thread)
	{
		if (list != null && post != null)
		{
			PageImpressionListItem val = list.AddListItem();
			val.Id = post.Id;
			val.ClientId = post.Id;
			if (thread != null && post.AuthorIndex >= 0 && post.AuthorIndex < thread.Actors.Length && !string.IsNullOrEmpty(thread.Actors[post.AuthorIndex].AccountName))
			{
				val.Author = thread.Actors[post.AuthorIndex].AccountName;
			}
		}
	}

	private void AddThreadToPageImpression(SPSocialThread thread)
	{
		if (_loggingWebPart == null || thread == null)
		{
			return;
		}
		string mbThreadOwnerID = string.Empty;
		string mbThreadOwnerSID = string.Empty;
		Guid mbPostUniqueID = Guid.Empty;
		int mbRootPostID = -1;
		int mbPostID = -1;
		MicroBlogEntityType entityType = MicroBlogEntityType.None;
		Guid siteID = Guid.Empty;
		Guid webID = Guid.Empty;
		Guid uniqueID = Guid.Empty;
		Guid partitionID = Guid.Empty;
		if (MBUtilities.FromPostIdentifier(thread.RootPost.Id, ref mbThreadOwnerID, ref mbThreadOwnerSID, ref mbPostUniqueID, ref mbRootPostID, ref mbPostID, ref entityType, ref siteID, ref webID, ref uniqueID, ref partitionID))
		{
			PageImpressionList val = _loggingWebPart.AddList(uniqueID, true);
			val.ListType = "Microfeed";
			AddPostToPageImpression(val, thread.RootPost, thread);
			SPSocialPost[] replies = thread.Replies;
			foreach (SPSocialPost post in replies)
			{
				AddPostToPageImpression(val, post, thread);
			}
		}
	}

	protected void WriteInitialDataToPage(HtmlTextWriter writer, string fullMicrofeedDivCustomAttributes = "")
	{
		if (Thread != null)
		{
			HtmlJsonUtil.WriteHtmlJsonData(Thread, writer, null, "ms-microfeedthreadviewthread");
			AddThreadToPageImpression(Thread);
		}
		if (InitialFeed != null)
		{
			HtmlJsonUtil.WriteHtmlJsonData(InitialFeed, writer, null, "ms-microfeedinitialdata");
			SPSocialThread[] threads = InitialFeed.Threads;
			foreach (SPSocialThread thread in threads)
			{
				AddThreadToPageImpression(thread);
			}
		}
		if (SitesFollowed != null)
		{
			HtmlJsonUtil.WriteHtmlJsonData(SitesFollowed, writer, null, "ms-microfeedsitesfolloweddata");
		}
		if (CurrentUser != null)
		{
			HtmlJsonUtil.WriteHtmlJsonData(CurrentUser, writer, null, "ms-microfeedcurrentuser");
		}
		if (IsFallbackModeOn && FallbackSitesNameUrlPairs != null)
		{
			HtmlJsonUtil.WriteHtmlJsonData(FallbackSitesNameUrlPairs, writer, null, "ms-microfeedfallbacksitesnameurlpairs");
		}
		if (IsFallbackModeOn && FallbackUsersNameUrlPairs != null)
		{
			HtmlJsonUtil.WriteHtmlJsonData(FallbackUsersNameUrlPairs, writer, null, "ms-microfeedfallbackusersnameurlpairs");
		}
		HtmlJsonUtil.WriteHtmlJsonData(IsFallbackModeOn, writer, null, "ms-microfeedisfallbackmodeon");
		HtmlJsonUtil.WriteHtmlJsonData(IsFeedActivityPublic, writer, null, "ms-microfeedisfeedactivitypublic");
		HtmlJsonUtil.WriteHtmlJsonData(SPMicrofeedAttachmentStore.FileAttachmentsEnabled, writer, null, "ms-microfeedfileattachmentsenabled");
		HtmlJsonUtil.WriteHtmlJsonData(MicroBlogLimits.MaxMentionsPerReply, writer, null, "ms-microfeedmentions");
		HtmlJsonUtil.WriteHtmlJsonData(MicroBlogLimits.MaxTagsPerPost, writer, null, "ms-microfeedtags");
		HtmlJsonUtil.WriteHtmlJsonData(MicroBlogLimits.MaxContentLength, writer, null, "ms-microfeedcharlimit");
		writer.Write("<div id=\"ms-microfeeddiv\" class=\"ms-microfeed-fullMicrofeedDiv\" errorString=\"" + ErrorString + "\" statusCode=\"" + ((StatusCode == -1) ? "" : string.Concat(StatusCode)) + "\" " + fullMicrofeedDivCustomAttributes + " >");
		writer.Write("</div>");
	}

	protected bool IsThreadViewPage()
	{
		return !string.IsNullOrEmpty(ThreadViewThreadId);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		base.RenderWebPart(writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	public override string[] GetThemedImages()
	{
		return new string[9] { "Announcements.11x11x32.png", "AskMeAboutUpdated.11x11x32.png", "Birthday.11x11x32.png", "Like.11x11x32.png", "mention.11x11x32.png", "NowFollowing.11x11x32.png", "RepliedTo.11x11x32.png", "SelectionCheckmarkColumn.10x10x32.png", "Tag.11x11x32.png" };
	}
}
