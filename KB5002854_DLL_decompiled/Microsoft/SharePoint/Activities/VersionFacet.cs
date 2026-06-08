using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "7ED6FD4F-1320-4C2F-ABDE-DCBE1CD408B2", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class VersionFacet
{
	[ClientCallable(Name = "newVersion")]
	public string NewVersion { get; internal set; }
}
