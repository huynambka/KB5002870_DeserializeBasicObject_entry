using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "0EB235B9-F25C-4A38-B403-FD9CF2819F72", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class GetMentionFacet
{
	[ClientCallable(Name = "mentionees")]
	[DataMember]
	public List<ActivityIdentity> Mentionees { get; internal set; }
}
