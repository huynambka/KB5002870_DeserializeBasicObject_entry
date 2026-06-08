namespace Microsoft.Office.Server.Utilities;

internal static class MobileUrlUtility
{
	private static string BaseUrl = "sharepoint://";

	private static string QueryParameter_App = "app";

	private static string QueryParameter_Context = "context";

	private static string QueryParameter_ResourceType = "resource_type";

	private static string QueryParameter_ResourceId = "resource_id";

	private static string QueryParameter_Description = "desc";

	private static string QueryValue_App_Feed = "feed";

	private static string QueryValue_App_People = "people";

	private static string QueryValue_Context_Reply = "reply";

	private static string QueryValue_Context_Mention = "mention";

	private static string QueryValue_Context_UserStartFollowing = "userstartfollowing";

	private static string QueryValue_ResourceType_ThreadID = "threadID";

	private static string QueryValue_ResourceType_AccountName = "accountname";

	internal static string GetThreadUrl(string threadIdentifier, string postIdentifier, bool isMention)
	{
		return GetMobileUrl(QueryValue_App_Feed, isMention ? QueryValue_Context_Mention : QueryValue_Context_Reply, QueryValue_ResourceType_ThreadID, threadIdentifier, postIdentifier);
	}

	internal static string GetPublicProfileUrl(string accountName)
	{
		return GetMobileUrl(QueryValue_App_People, QueryValue_Context_UserStartFollowing, QueryValue_ResourceType_AccountName, accountName, null);
	}

	private static string GetMobileUrl(string app, string context, string resourceType, string resourceId, string description)
	{
		string url = BaseUrl;
		AppendQueryParameterIfNeeded(ref url, QueryParameter_App, app);
		AppendQueryParameterIfNeeded(ref url, QueryParameter_Context, context);
		AppendQueryParameterIfNeeded(ref url, QueryParameter_ResourceType, resourceType);
		AppendQueryParameterIfNeeded(ref url, QueryParameter_ResourceId, resourceId);
		AppendQueryParameterIfNeeded(ref url, QueryParameter_Description, description);
		return url;
	}

	private static void AppendQueryParameterIfNeeded(ref string url, string key, string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			url = UrlUtility.SafeAppendQueryStringParameter(url, key, value);
		}
	}
}
