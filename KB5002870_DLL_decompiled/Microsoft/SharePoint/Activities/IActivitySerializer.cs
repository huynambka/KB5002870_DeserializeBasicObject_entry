namespace Microsoft.SharePoint.Activities;

internal interface IActivitySerializer
{
	string Serialize(ISPActivity activity, ActivityResource resource);
}
