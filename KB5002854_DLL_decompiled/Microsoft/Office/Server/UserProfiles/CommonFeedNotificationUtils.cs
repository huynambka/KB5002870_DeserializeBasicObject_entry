using System;
using Microsoft.Office.Server.Social;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal static class CommonFeedNotificationUtils
{
	internal static class Constants
	{
		public static readonly Guid CommunitySite_FeatureId;

		public const string Href_CloseTag = "</a>";

		public const string Href_OpenTag = "<a href=\"{0}\">";

		public const string LinkFormat = "<a href=\"{0}\">{1}</a>";

		public const string PlaceHolderBlog = "{Blog}";

		public const string PlaceHolderContent = "{Content}";

		public const string PlaceHolderItem = "{Item}";

		public const string PlaceHolderLevel = "{Level}";

		public const string PlaceHolderPost = "{Post}";

		public const string PlaceHolderRating = "{Rating}";

		public const string PlaceHolderSite = "{Site}";
	}

	internal static void AddFeedNotification(SPUser user, SPWeb web, string postDefinitionName, Microsoft.Office.Server.UserProfiles.ActivitiesPrivacyOptions option, SPSocialPostDefinitionDataItem[] definitionDataItems, Uri securityUri)
	{
	}

	internal static void AddFeedNotification(SPUser user, SPWeb web, Microsoft.Office.Server.UserProfiles.ActivitiesPrivacyOptions option, SPSocialPostCreationData postCreationData)
	{
	}

	internal static SPSocialPostDefinitionDataItem GetDataItemForListItem(SPWeb web, SPListItem listItem, out string securityUrl, string placeHolder = "{Item}", string newTitle = null, bool useTopicTitle = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPSocialPostDefinitionDataItem GetDataItemForSite(SPWeb web)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static SPServiceContext GetServiceContext(SPWeb web)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static UserProfile GetUserProfile(SPWeb web, SPUser user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
