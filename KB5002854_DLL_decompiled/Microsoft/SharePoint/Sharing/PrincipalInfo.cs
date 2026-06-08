using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "91D5E7A9-FD99-4B7B-9F7F-ADCA1BF31F05", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class PrincipalInfo
{
	[ClientCallableProperty(Name = "role")]
	public Role Role { get; set; }

	[ClientCallableProperty(Name = "principal")]
	public Principal Principal { get; set; }
}
