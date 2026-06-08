using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Sharing;

internal class SPShareSettings
{
	public Guid? ShareId { get; set; }

	public SharingLinkKind ShareKind { get; private set; }

	public SPUser CurrentUser { get; set; }

	public SPGroup Group { get; set; }

	public SPRoleDefinition RoleDefinition { get; set; }

	public DateTime? ExpirationDateTime { get; set; }

	public string AuthKey { get; set; }

	public bool HasLinkClaim { get; set; }

	public bool AllowAnonymousAccess { get; set; }

	public bool AllowExternalUserAccess { get; set; }

	public bool RestrictShareMembership { get; set; }

	public List<Invitee> Invitees { get; set; }

	public bool UpdatePassword { get; set; }

	public string Password { get; set; }

	public List<Invitee> InviteesToRemove { get; set; }

	internal bool PreventACLPropagation { get; set; }

	public SPShareSettings(SharingLinkKind shareKind)
	{
		ShareKind = shareKind;
		ShareId = null;
		UpdateVariablesForLegacyKinds();
	}

	public SPShareSettings(SharingLinkKind shareKind, Guid shareId)
	{
		ShareKind = shareKind;
		ShareId = shareId;
		UpdateVariablesForLegacyKinds();
	}

	private void UpdateVariablesForLegacyKinds()
	{
		switch (ShareKind)
		{
		case SharingLinkKind.AnonymousView:
		case SharingLinkKind.AnonymousEdit:
			AllowAnonymousAccess = true;
			break;
		case SharingLinkKind.OrganizationView:
		case SharingLinkKind.OrganizationEdit:
			AllowAnonymousAccess = false;
			break;
		}
	}
}
