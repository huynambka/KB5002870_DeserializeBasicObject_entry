using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "166665BE-3D9B-4765-A29C-8A197FADF01A", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class LinkInvitation
{
	[ClientCallableProperty(Name = "invitee")]
	public Principal Invitee { get; set; }

	[ClientCallableProperty(Name = "invitedBy")]
	public Principal InvitedBy { get; set; }

	[ClientCallableProperty(Name = "invitedOn")]
	public string InvitedOn { get; set; }
}
