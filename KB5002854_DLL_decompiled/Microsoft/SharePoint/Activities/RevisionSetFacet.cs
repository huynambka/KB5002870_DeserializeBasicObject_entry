using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "A0E5DE75-4D0A-40EC-A5B3-A150696207D9", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal sealed class RevisionSetFacet
{
	[ClientCallableProperty(Name = "revisions")]
	public List<RevisionInfo> Revisions { get; internal set; }

	[ClientCallableProperty(Name = "author")]
	public ActivityClientIdentity Author { get; internal set; }
}
