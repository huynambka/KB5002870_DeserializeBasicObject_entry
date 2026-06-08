using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RecycleBinItemType")]
[SubsetCallableType]
public enum SPRecycleBinItemType
{
	[ClientCallable(Name = "None")]
	Invalid,
	File,
	FileVersion,
	ListItem,
	List,
	Folder,
	FolderWithLists,
	Attachment,
	ListItemVersion,
	CascadeParent,
	Web,
	App
}
