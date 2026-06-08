using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "self", RequiredRight = ResourceRight.None, ServerTypeId = "0856D9D8-EDF2-4E65-8559-F6795236E360", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class SelfFacet
{
}
