using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "B94A9214-CF6D-4ADD-95E7-49DF4CEFB612", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public enum NavigationLinkType
{
	Root,
	FriendlyUrl,
	SimpleLink
}
