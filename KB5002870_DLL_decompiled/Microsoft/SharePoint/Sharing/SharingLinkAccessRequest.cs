using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "52F77AAE-0FED-4F77-B13D-1C039129F39D", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class SharingLinkAccessRequest
{
	[ClientCallableProperty(Name = "ensureAccess")]
	public bool EnsureAccess { get; set; }

	[ClientCallableProperty(Name = "password")]
	public string Password { get; set; }
}
