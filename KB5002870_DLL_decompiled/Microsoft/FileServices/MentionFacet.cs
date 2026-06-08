using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "mentionAction", RequiredRight = ResourceRight.None, ServerTypeId = "AF265671-09F8-490E-B72D-A0D489D1FFD7", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class MentionFacet
{
	[ClientCallableProperty(Name = "mentionees", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public List<IdentitySet> Mentionees { get; internal set; }

	internal MentionFacet()
	{
	}
}
