namespace Microsoft.SharePoint.Sharing;

internal enum ShareByLinkFailureReason
{
	None,
	ForceCheckoutEditLink,
	Disabled,
	NotSupportedByWOPI,
	ListItemNotFound,
	ParentListIsPrivate,
	DocLibIsCatalog,
	IRMIsEnabled,
	NonClaimsWebapp,
	ParentListIsNull,
	RoledefinitionNotFound,
	ListItemNotShareableByLink,
	AccessDeniedToAnonGuest,
	AccessDeniedNotEnoughPermissions,
	DocumentIsProtectedByDLP,
	AnonymousEditLinkNotAllowedByTenant,
	UserBlockedByWhoCanShareSettings,
	ShareDoesNotExist,
	ExternalInviteeNotAllowed,
	SecurableNotFound,
	UserIsInBlockedSecurityGroupForODB
}
