using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "defaultColumnValue", RequiredRight = ResourceRight.None, ServerTypeId = "98878e25-4656-43d8-9a17-61c4838b1aca", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class DefaultColumnValueFacet
{
	[ClientCallableProperty(Name = "formula", RequiredRight = ResourceRight.None)]
	public string Formula { get; set; }

	[ClientCallableProperty(Name = "value", RequiredRight = ResourceRight.None)]
	public string Value { get; set; }
}
