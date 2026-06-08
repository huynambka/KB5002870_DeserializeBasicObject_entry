using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "hashes", RequiredRight = ResourceRight.None, ServerTypeId = "54E4B13A-AF2F-4AAC-8F8B-4CD2EC50E37E", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class HashesFacet
{
	[ClientCallableProperty(Name = "quickXorHash", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string QuickXorHash { get; set; }
}
