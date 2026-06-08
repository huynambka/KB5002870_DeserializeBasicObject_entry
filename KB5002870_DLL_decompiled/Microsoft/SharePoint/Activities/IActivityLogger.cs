namespace Microsoft.SharePoint.Activities;

internal interface IActivityLogger
{
	void LogHashtagActivity(SPListItem listItem, string hashtagValue);

	void LogSpotlightActivity(SPListItem listItem);

	void LogCommentActivity(SPListItem listItem);
}
