namespace Microsoft.SharePoint.Sharing.Internal;

internal interface ISharingAsyncTask
{
	bool HasWorkToDo { get; }

	bool Run(SPWeb web, SPListItem listItem);
}
