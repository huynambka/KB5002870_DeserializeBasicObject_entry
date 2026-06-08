using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "package", RequiredRight = ResourceRight.None, ServerTypeId = "7222EF4E-D752-4B77-A333-DA3CDCE8B162", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class PackageFacet
{
	[ClientCallableProperty(Name = "type", RequiredRight = ResourceRight.None)]
	public string Type { get; set; }
}
