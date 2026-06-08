using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "298F5C7C-DCD6-40EA-B0BF-86EE4E92AA26", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class ShareLinkSettings
{
	[ClientCallableProperty(Name = "shareId")]
	public Guid ShareId { get; set; }

	[ClientCallableProperty(Name = "linkKind")]
	public SharingLinkKind LinkKind { get; set; }

	[ClientCallableProperty(Name = "expiration")]
	public string Expiration { get; set; }

	[ClientCallableProperty(Name = "role")]
	public Role Role { get; set; }

	[ClientCallableProperty(Name = "allowAnonymousAccess")]
	public bool AllowAnonymousAccess { get; set; }

	[ClientCallableProperty(Name = "restrictShareMembership")]
	public bool RestrictShareMembership { get; set; }

	[ClientCallableProperty(Name = "updatePassword")]
	public bool UpdatePassword { get; set; }

	[ClientCallableProperty(Name = "password")]
	public string Password { get; set; }

	[ClientCallableProperty(Name = "inviteesToRemove")]
	public List<Principal> InviteesToRemove { get; set; }
}
