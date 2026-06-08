using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPListCategoryType
{
	None,
	Libraries,
	Communications,
	Tracking,
	CustomLists
}
