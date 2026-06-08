using System;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

internal static class CommonFeedNotificationUtils
{
	internal static class Constants
	{
		public const string PlaceHolderBlog = "{Blog}";

		public const string PlaceHolderPost = "{Post}";

		public const string PlaceHolderItem = "{Item}";

		public const string PlaceHolderRating = "{Rating}";

		public const string PlaceHolderLevel = "{Level}";

		public const string PlaceHolderSite = "{Site}";

		public const string PlaceHolderContent = "{Content}";

		public const string LinkFormat = "<a href=\"{0}\">{1}</a>";

		public const string Href_OpenTag = "<a href=\"{0}\">";

		public const string Href_CloseTag = "</a>";

		public static readonly Guid CommunitySite_FeatureId = new Guid("961D6A9C-4388-4cf2-9733-38EE8C89AFD4");
	}

	internal static void AddFeedNotification(SPUser user, SPWeb web, string postDefinitionName, ActivitiesPrivacyOptions option, SPSocialPostDefinitionDataItem[] definitionDataItems, Uri securityUri)
	{
		//IL_0044: Expected O, but got Unknown
		try
		{
			SPSocialPostDefinitionData sPSocialPostDefinitionData = new SPSocialPostDefinitionData();
			sPSocialPostDefinitionData.Name = postDefinitionName;
			sPSocialPostDefinitionData.Items = definitionDataItems;
			SPSocialPostCreationData sPSocialPostCreationData = new SPSocialPostCreationData();
			sPSocialPostCreationData.SecurityUris = new Uri[1] { securityUri };
			sPSocialPostCreationData.DefinitionData = sPSocialPostDefinitionData;
			AddFeedNotification(user, web, option, sPSocialPostCreationData);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2418112u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "FeedNotificationUtils.AddFeedNotification(): exception while building the post: {0}", ((object)ex2).ToString());
		}
		catch (WebException ex3)
		{
			ULS.SendTraceTag(25978497u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "FeedNotificationUtils.AddFeedNotification(): exception while building the post: {0}", ex3.ToString());
		}
	}

	internal static void AddFeedNotification(SPUser user, SPWeb web, ActivitiesPrivacyOptions option, SPSocialPostCreationData postCreationData)
	{
		//IL_00a4: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		ULS.SendTraceTag(2209869u, ULSCat.msoulscat_SPS_Communities, VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityMentionMonitoring) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "CommonFeedNotificationUtils.AddFeedNotification(): start feed notification of type: {0}", postCreationData.DefinitionData.Name);
		try
		{
			UserProfile userProfile = GetUserProfile(web, user);
			if (userProfile != null && (userProfile.PersonalSiteCapabilities & PersonalSiteCapabilities.Social) == PersonalSiteCapabilities.Social && userProfile.FeedPrivacyActivity.HasFlag(option))
			{
				SPServiceContext serviceContext = GetServiceContext(web);
				SPServiceContextScope val = new SPServiceContextScope(serviceContext);
				try
				{
					SPSocialFeedManager sPSocialFeedManager = new SPSocialFeedManager(userProfile, serviceContext, user.UserToken);
					sPSocialFeedManager.CreatePost(null, postCreationData);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2209870u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "FeedNotificationUtils.AddFeedNotification(): exception while adding feed notification: {0}", ((object)ex2).ToString());
		}
		catch (WebException ex3)
		{
			ULS.SendTraceTag(25978498u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "FeedNotificationUtils.AddFeedNotification(): exception while adding feed notification: {0}", ex3.ToString());
		}
		ULS.SendTraceTag(2209871u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommonFeedNotificationUtils.AddFeedNotification(): end feed notification of type: {0}", postCreationData.DefinitionData.Name);
	}

	internal static SPSocialPostDefinitionDataItem GetDataItemForListItem(SPWeb web, SPListItem listItem, out string securityUrl, string placeHolder = "{Item}", string newTitle = null, bool useTopicTitle = false)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Invalid comparison between Unknown and I4
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		securityUrl = string.Format(CultureInfo.InvariantCulture, "{0}?ID={1}", new object[2]
		{
			web.Site.MakeFullUrl(listItem.ParentList.DefaultDisplayFormUrl),
			((SPItem)listItem).ID
		});
		string uriString = securityUrl;
		if ((int)listItem.ParentList.BaseTemplate == 101 || (int)listItem.ParentList.BaseTemplate == 119)
		{
			securityUrl = SPUrlUtility.CombineUrl(web.Url, listItem.Url);
		}
		else if ((int)listItem.ParentList.BaseTemplate == 108 && listItem.Folder != null)
		{
			securityUrl = SPUrlUtility.CombineUrl(web.Url, listItem.Folder.Url);
		}
		else if ((int)listItem.ParentList.BaseTemplate == 301)
		{
			securityUrl = web.Url;
		}
		else if ((int)listItem.ParentList.BaseTemplate == 109 && listItem.File != null && listItem.File.ParentFolder != null)
		{
			securityUrl = securityUrl + "&RootFolder=" + listItem.File.ParentFolder.ServerRelativeUrl;
		}
		if (web.Features[Constants.CommunitySite_FeatureId] != null)
		{
			SPContentTypeId id = listItem.ContentType.Id;
			if (((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.Discussion))
			{
				uriString = SPUrlUtility.CombineUrl(web.Url, "SitePages/" + StringResourceManager.GetStringWithCultureInfo("FeedNotifications_TopicPageName", web.UICulture) + ".aspx?RootFolder=" + HttpUtility.UrlEncode(listItem[SPBuiltInFieldId.FileRef] as string));
			}
			SPContentTypeId id2 = listItem.ContentType.Id;
			if (!((SPContentTypeId)(ref id2)).IsChildOf(SPBuiltInContentTypeId.Message))
			{
				SPContentTypeId id3 = listItem.ContentType.Id;
				if (!((SPContentTypeId)(ref id3)).IsChildOf(SPBuiltInContentTypeId.Discussion))
				{
					goto IL_01ba;
				}
			}
			securityUrl = web.Url;
		}
		goto IL_01ba;
		IL_01ba:
		string text = string.Empty;
		if (((SPItem)listItem).Fields.Contains(SPBuiltInFieldId.Title) && listItem[SPBuiltInFieldId.Title] != null)
		{
			text = listItem[SPBuiltInFieldId.Title].ToString();
		}
		SPContentTypeId id4 = listItem.ContentType.Id;
		if (((SPContentTypeId)(ref id4)).IsChildOf(SPBuiltInContentTypeId.Message))
		{
			if (useTopicTitle)
			{
				try
				{
					int num = Convert.ToInt32(listItem[SPBuiltInFieldId.ParentFolderId], CultureInfo.InvariantCulture);
					SPListItem itemById = listItem.ParentList.GetItemById(num);
					if (itemById[SPBuiltInFieldId.Title] != null)
					{
						text = itemById[SPBuiltInFieldId.Title].ToString();
					}
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(2418113u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommonFeedNotificationUtils.AddFeedNotification(): Unable to get parent element id: {0}", ex.ToString());
				}
				catch (InvalidCastException ex2)
				{
					ULS.SendTraceTag(2418114u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommonFeedNotificationUtils.AddFeedNotification(): Unable to get parent element id: {0}", ex2.ToString());
				}
				catch (OverflowException ex3)
				{
					ULS.SendTraceTag(2418115u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommonFeedNotificationUtils.AddFeedNotification(): Unable to get parent element id: {0}", ex3.ToString());
				}
			}
			else
			{
				string previewBody = GetPreviewBody(listItem);
				if (!string.IsNullOrEmpty(previewBody))
				{
					text = previewBody;
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			SPContentTypeId id5 = listItem.ContentType.Id;
			if (((SPContentTypeId)(ref id5)).IsChildOf(SPBuiltInContentTypeId.Document) && ((SPItem)listItem).Fields.Contains(SPBuiltInFieldId.FileLeafRef) && listItem[SPBuiltInFieldId.FileLeafRef] != null)
			{
				text = listItem[SPBuiltInFieldId.FileLeafRef] as string;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = StringResourceManager.GetStringWithCultureInfo("FeedNotifications_ListItem_NoTitlePlaceholder", CultureInfo.CurrentUICulture);
			}
		}
		if (!string.IsNullOrEmpty(newTitle))
		{
			text = newTitle;
		}
		SPSocialPostDefinitionDataItem sPSocialPostDefinitionDataItem = new SPSocialPostDefinitionDataItem();
		sPSocialPostDefinitionDataItem.ItemType = SPSocialPostDefinitionDataItemType.Link;
		sPSocialPostDefinitionDataItem.PlaceholderName = placeHolder;
		sPSocialPostDefinitionDataItem.Text = text;
		sPSocialPostDefinitionDataItem.Uri = new Uri(uriString);
		return sPSocialPostDefinitionDataItem;
	}

	internal static SPSocialPostDefinitionDataItem GetDataItemForSite(SPWeb web)
	{
		SPSocialPostDefinitionDataItem sPSocialPostDefinitionDataItem = new SPSocialPostDefinitionDataItem();
		sPSocialPostDefinitionDataItem.ItemType = SPSocialPostDefinitionDataItemType.Site;
		sPSocialPostDefinitionDataItem.PlaceholderName = "{Site}";
		sPSocialPostDefinitionDataItem.Text = web.Title;
		sPSocialPostDefinitionDataItem.Uri = new Uri(web.Url);
		return sPSocialPostDefinitionDataItem;
	}

	private static string GetPreviewBody(SPListItem listItem)
	{
		string result = string.Empty;
		string text = listItem[SPBuiltInFieldId.Body] as string;
		if (!string.IsNullOrEmpty(text))
		{
			result = HttpUtility.HtmlDecode(text);
			Regex regex = new Regex("<(.|\n)+?>");
			result = regex.Replace(result, "");
			result = result.Trim("\t\r\n \u00a0".ToCharArray());
			result = TrimStringWithEllipsis(result, 50);
		}
		return result;
	}

	private static string TrimStringWithEllipsis(string str, int maxLength)
	{
		string text = str;
		string stringWithCultureInfo = StringResourceManager.GetStringWithCultureInfo("FeedNotifications_Ellipsis", CultureInfo.CurrentUICulture);
		if (maxLength >= stringWithCultureInfo.Length && !string.IsNullOrEmpty(text) && text.Length > maxLength)
		{
			text = text.Substring(0, Math.Max(checked(maxLength - stringWithCultureInfo.Length), 0));
			text += stringWithCultureInfo;
		}
		return text;
	}

	public static SPServiceContext GetServiceContext(SPWeb web)
	{
		SPServiceContext val = null;
		val = SPServiceContext.GetContext(web.Site);
		if (val == (SPServiceContext)null)
		{
			ULS.SendTraceTag(2209872u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "FeedNotificationUtils.GetServiceContext(): Service context is null");
		}
		return val;
	}

	public static UserProfile GetUserProfile(SPWeb web, SPUser user)
	{
		//IL_006d: Expected O, but got Unknown
		UserProfile userProfile = null;
		try
		{
			SPServiceContext serviceContext = GetServiceContext(web);
			if (serviceContext != (SPServiceContext)null)
			{
				if (UserProfileManager.IsAvailable(serviceContext))
				{
					UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader(serviceContext).GetUserProfileManager();
					if (userProfileManager != null && user != null)
					{
						userProfile = userProfileManager.GetUserProfile(((SPPrincipal)user).LoginName);
						if (userProfile == null)
						{
							ULS.SendTraceTag(2209873u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "FeedNotificationUtils.GetUserProfile(): Cannot create UserProfile object for the current user");
						}
					}
				}
				else
				{
					ULS.SendTraceTag(2209874u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "FeedNotificationUtils.GetUserProfile(): User Profile Manager is not available");
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2209875u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "FeedNotificationUtils.GetUserProfile(): exception while getting user profile: {0}", ((object)ex2).ToString());
		}
		catch (UserProfileException ex3)
		{
			ULS.SendTraceTag(2209876u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "FeedNotificationUtils.GetUserProfile(): exception while getting user profile: {0}", ex3.ToString());
		}
		return userProfile;
	}
}
