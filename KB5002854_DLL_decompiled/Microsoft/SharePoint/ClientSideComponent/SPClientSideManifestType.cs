using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent;

[ClientCallableType(ServerTypeId = "04B81C8D-35A1-4575-8A53-B4FBC686524B", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
public enum SPClientSideManifestType
{
	Unknown,
	Component,
	Container
}
