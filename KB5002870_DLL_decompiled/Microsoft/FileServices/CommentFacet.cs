using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "commentAction", RequiredRight = ResourceRight.None, ServerTypeId = "8BF66209-FC58-4D12-BD06-77E03A9C059A", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class CommentFacet
{
	[ClientCallableProperty(Name = "isReply", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public bool IsReply { get; internal set; }

	[ClientCallableProperty(Name = "participants", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public List<IdentitySet> Participants { get; internal set; }

	[ClientCallableProperty(Name = "parentAuthor", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public IdentitySet ParentAuthor { get; internal set; }

	internal CommentFacet()
	{
	}
}
