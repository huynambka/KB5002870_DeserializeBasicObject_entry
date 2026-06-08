using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "itemActionStatFacet", RequiredRight = ResourceRight.None, ServerTypeId = "4E23EB02-BE0D-48E1-B495-DCA1AC37DC6E", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class ItemActionStatFacet
{
	[ClientCallableProperty(Name = "actionCount", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public int ActionCount { get; set; }
}
