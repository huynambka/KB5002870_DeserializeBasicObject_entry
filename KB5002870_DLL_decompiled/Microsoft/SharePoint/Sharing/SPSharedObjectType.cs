using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(Name = "SharedObjectType", IsBeta = true)]
public enum SPSharedObjectType
{
	Unknown,
	File,
	Folder,
	Item,
	List,
	Web,
	Max
}
