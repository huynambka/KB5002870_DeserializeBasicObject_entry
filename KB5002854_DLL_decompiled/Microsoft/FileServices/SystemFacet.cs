using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "system", RequiredRight = ResourceRight.None, ServerTypeId = "e48f9ec6-e797-46a2-91ee-cc9067463f8c", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class SystemFacet
{
}
