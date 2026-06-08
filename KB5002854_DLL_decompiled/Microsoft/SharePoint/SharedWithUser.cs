using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{01D693D9-72C2-4531-9FB9-105C88B6706B}", ValueObject = true)]
internal sealed class SharedWithUser
{
	[ClientCallableProperty(SetProperty = false)]
	public string Email { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string Name { get; set; }
}
