using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent;

[ClientCallableType(ServerTypeId = "741214A4-77EC-4035-860F-2EF56A68F17F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
public enum SPClientSideQueryStatus
{
	Success,
	ErrorNotFound,
	ErrorDisabled,
	ErrorInvalidManifest,
	ErrorCustomScriptDisabled,
	ErrorFeatureNotEnabled
}
