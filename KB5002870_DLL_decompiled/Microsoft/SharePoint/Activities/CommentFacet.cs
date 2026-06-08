using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "35CC064A-D3D3-4E79-BF4E-6EC85437AE70", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class CommentFacet
{
	[ClientCallableProperty(Name = "commentText")]
	[DataMember]
	public string CommentText { get; set; }

	[ClientCallableProperty(Name = "parentAuthor")]
	[DataMember]
	public ActivityClientIdentity ParentAuthor { get; set; }

	[ClientCallableProperty(Name = "participants")]
	[DataMember]
	public ActivityClientIdentity[] Participants { get; set; }
}
