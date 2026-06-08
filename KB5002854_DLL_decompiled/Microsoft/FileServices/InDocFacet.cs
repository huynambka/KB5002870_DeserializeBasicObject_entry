using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "inDoc", RequiredRight = ResourceRight.None, ServerTypeId = "66A48B41-A9EC-46F4-92A7-07EB7C574742", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class InDocFacet
{
	[ClientCallableProperty(Name = "contentId", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public string ContentId { get; internal set; }

	[ClientCallableProperty(Name = "navigationId", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public string NavigationId { get; internal set; }

	internal InDocFacet()
	{
	}
}
