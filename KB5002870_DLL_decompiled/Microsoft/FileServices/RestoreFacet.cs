using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "restoreAction", RequiredRight = ResourceRight.None, ServerTypeId = "EB389C31-DE5C-4434-BC44-0A389654B5AC", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class RestoreFacet
{
	internal RestoreFacet()
	{
	}
}
