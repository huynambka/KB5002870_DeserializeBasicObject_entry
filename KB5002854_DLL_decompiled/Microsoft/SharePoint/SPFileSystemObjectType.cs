using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileSystemObjectType")]
[SubsetCallableType]
public enum SPFileSystemObjectType
{
	Invalid = -1,
	File,
	Folder,
	Web
}
