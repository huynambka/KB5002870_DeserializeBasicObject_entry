using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "36D4B4DD-0113-4ADB-B5D8-F949278A307F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class GetCommentFacet
{
	[ClientCallable(Name = "isReply")]
	[DataMember]
	public bool IsReply { get; internal set; }

	[ClientCallable(Name = "participants")]
	public List<ActivityIdentity> Participants { get; internal set; }

	[ClientCallable(Name = "parentAuthor")]
	public Principal ParentAuthor { get; internal set; }
}
