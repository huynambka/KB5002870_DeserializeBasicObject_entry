using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "moveAction", RequiredRight = ResourceRight.None, ServerTypeId = "B73E525B-5FA4-41DC-B5F3-A65E9BD920B8", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class MoveFacet
{
	[ClientCallableProperty(Name = "to", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string To { get; internal set; }

	[ClientCallableProperty(Name = "From", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string From { get; internal set; }

	[ClientCallableProperty(Name = "objectType", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public string ObjectType { get; internal set; }

	internal MoveFacet()
	{
	}
}
