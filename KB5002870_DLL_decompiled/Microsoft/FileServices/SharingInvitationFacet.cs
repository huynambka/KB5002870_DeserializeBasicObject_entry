using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "sharingInvitation", RequiredRight = ResourceRight.None, ServerTypeId = "7A7BB19A-5F71-4ECD-A00A-B7466EFC14AE", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SharingInvitationFacet
{
	private string m_email;

	private bool m_signInRequired;

	private IdentitySet m_invitedBy;

	[ClientCallable(Name = "email", RequiredRight = ResourceRight.None)]
	public string Email => m_email;

	[ClientCallable(Name = "signInRequired", RequiredRight = ResourceRight.None)]
	public bool SignInRequired => m_signInRequired;

	[ClientCallable(Name = "invitedBy", RequiredRight = ResourceRight.None)]
	public IdentitySet InvitedBy => m_invitedBy;

	internal SharingInvitationFacet()
	{
	}
}
