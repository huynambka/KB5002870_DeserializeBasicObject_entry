using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "NewsType", ServerTypeId = "b2af7318-891b-419e-a5fc-6e60ede38548", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal enum SPNewsItemType
{
	File,
	Folder,
	Link,
	ListItem,
	List,
	DocumentLibrary
}
