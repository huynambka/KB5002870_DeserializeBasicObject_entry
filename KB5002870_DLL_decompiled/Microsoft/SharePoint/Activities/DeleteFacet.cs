using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "FCF15208-795A-4271-B26B-F4D3AD158340", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class DeleteFacet
{
	[ClientCallable(Name = "name")]
	public string Name { get; internal set; }
}
