using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "48C88AA0-072E-4D62-B53A-DD6AA09AB53B", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class SharingFacet
{
	[ClientCallableProperty(Name = "recipients")]
	[DataMember]
	public List<ActivityIdentity> Recipients { get; internal set; }

	[ClientCallableProperty(Name = "sharingType")]
	[DataMember]
	public string SharingType { get; internal set; }
}
