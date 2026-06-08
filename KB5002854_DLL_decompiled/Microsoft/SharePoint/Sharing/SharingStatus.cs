using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, Internal = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
public enum SharingStatus
{
	Unavailable = -1,
	Private = 1,
	Shared = 2
}
