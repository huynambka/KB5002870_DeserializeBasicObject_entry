using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "root", RequiredRight = ResourceRight.None, ServerTypeId = "21D46186-E613-44DF-BD95-08BFE92A44E4", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class RootFacet
{
}
