using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Navigation;

[ClientCallableType(Name = "MenuNodeType", ValueObject = false, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{B85A901B-328E-4378-922F-4F9AE35B36E2}")]
public enum EditableAspMenuNodeType
{
	SimpleLink,
	FriendlyUrl
}
