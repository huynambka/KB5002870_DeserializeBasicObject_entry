using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent;

[ClientCallableType(ServerTypeId = "028F1D63-579B-493A-ADF7-E050B9D9BF5D", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
public enum SPClientSideComponentType
{
	Unknown,
	WebPart,
	Application,
	Library,
	Extension
}
