using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "dataLossPreventionInfo", RequiredRight = ResourceRight.None, ServerTypeId = "17F3C4B2-05F8-457D-B227-C98813014694", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true)]
internal sealed class DlpPolicyType
{
}
