using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "94E19CA3-4597-40D6-A4C1-85088CC69D06", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class InDocFacet
{
	[ClientCallable(Name = "contentId")]
	[DataMember]
	public string ContentId { get; internal set; }

	[ClientCallable(Name = "navigationId")]
	[DataMember]
	public string NavigationId { get; internal set; }
}
