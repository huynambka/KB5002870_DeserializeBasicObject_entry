namespace Microsoft.SharePoint.Activities;

internal interface INotificationService
{
	void Notify(SPFile spFile, string clientId, string created, string contentId, string serverId, CommentFacet comment);

	void Notify(SPActivityObject activityObj, string activityId);
}
