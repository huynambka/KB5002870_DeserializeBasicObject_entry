using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "AEC235B8-F25C-4A38-B493-FD9CF2819F72", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal sealed class ActivityIdentity
{
	[ClientCallable(Name = "name")]
	[DataMember]
	public string Name { get; set; }

	[ClientCallable(Name = "email")]
	[DataMember]
	public string Email { get; set; }

	[ClientCallable(Name = "userPrincipalName")]
	[DataMember]
	public string UserPrincipalName { get; set; }

	[DataMember]
	public string UserKey { get; set; }
}
