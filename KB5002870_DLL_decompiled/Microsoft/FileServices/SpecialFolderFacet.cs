using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "specialFolder", RequiredRight = ResourceRight.None, ServerTypeId = "65C2343E-FB8D-407F-A58E-69D7C8E82199", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SpecialFolderFacet
{
	[ClientCallable(Name = "name", RequiredRight = ResourceRight.None)]
	public string Name { get; set; }

	internal SpecialFolderFacet(string name)
	{
		Name = name;
	}
}
