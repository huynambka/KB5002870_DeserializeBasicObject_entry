using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "editAction", RequiredRight = ResourceRight.None, ServerTypeId = "B95A44AA-2DEA-42EF-9D0F-7F14EAE29654", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class EditFacet
{
	internal EditFacet()
	{
	}
}
