using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "renameAction", RequiredRight = ResourceRight.None, ServerTypeId = "C7D964CB-85EF-473F-9F95-AFEFEC17C30F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class RenameFacet
{
	[ClientCallableProperty(Name = "oldName", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string OldName { get; internal set; }

	internal RenameFacet()
	{
	}
}
