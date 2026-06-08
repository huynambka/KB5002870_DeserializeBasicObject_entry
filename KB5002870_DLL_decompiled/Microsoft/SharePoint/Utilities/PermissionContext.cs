using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[SubsetCallableType]
public enum PermissionContext
{
	CurrentSite,
	CurrentList,
	CurrentItem,
	RootSite,
	CurrentFolder
}
