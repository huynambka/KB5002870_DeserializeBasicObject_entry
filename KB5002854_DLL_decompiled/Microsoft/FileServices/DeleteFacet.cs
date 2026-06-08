using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "deleteAction", RequiredRight = ResourceRight.None, ServerTypeId = "A065D234-E7B9-4B74-9F52-5A0EC7C55498", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class DeleteFacet
{
	[ClientCallableProperty(Name = "name", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string Name { get; internal set; }

	[ClientCallableProperty(Name = "objectType", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public string ObjectType { get; internal set; }

	internal DeleteFacet()
	{
	}
}
