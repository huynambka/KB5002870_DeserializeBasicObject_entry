namespace Microsoft.SharePoint.Activities;

internal interface INotificationFilter
{
	bool FilterOutNotification(SPListItem spListItem);
}
