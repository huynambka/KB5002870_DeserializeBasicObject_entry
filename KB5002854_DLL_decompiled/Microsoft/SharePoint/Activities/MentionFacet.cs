using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "D4B454B0-FA53-4C71-A34B-E349EDA5ED1D", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class MentionFacet
{
	[ClientCallableProperty(Name = "mentionees")]
	[DataMember]
	public ActivityClientIdentity[] Mentionees { get; set; }

	[ClientCallableProperty(Name = "commentContentId")]
	[DataMember]
	public string CommentContentId { get; set; }
}
