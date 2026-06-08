using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "93DC3A83-4670-4222-89BB-219F0280D1B9", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal sealed class RevisionInfo
{
	[ClientCallableProperty(Name = "id")]
	public string Id { get; internal set; }
}
