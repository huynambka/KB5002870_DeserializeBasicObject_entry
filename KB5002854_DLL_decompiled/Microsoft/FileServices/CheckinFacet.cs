using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "checkinAction", RequiredRight = ResourceRight.None, ServerTypeId = "3976A830-5ED1-4B52-ACBF-8188D56121D7", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class CheckinFacet
{
	internal CheckinFacet()
	{
	}
}
