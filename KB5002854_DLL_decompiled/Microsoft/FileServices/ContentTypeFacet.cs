using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "contentTypeFacet", RequiredRight = ResourceRight.None, ServerTypeId = "2a160145-2255-4d0b-b169-c5562c204ad1", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class ContentTypeFacet
{
	[ClientCallableProperty(Name = "id", RequiredRight = ResourceRight.None)]
	public string Id { get; set; }

	[ClientCallableProperty(Name = "name", RequiredRight = ResourceRight.None)]
	public string Name { get; set; }
}
