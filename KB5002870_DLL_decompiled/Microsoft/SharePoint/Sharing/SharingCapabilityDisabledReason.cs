using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, Internal = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
public enum SharingCapabilityDisabledReason
{
	Unavailable = -1,
	None,
	Disabled,
	NotShareableByLink,
	ParentListIsPrivate,
	ParentListIsCatalogDocLib,
	NotSupportedByWOPI,
	IRMIsEnabled,
	DocumentIsProtectedByDLP,
	ForceCheckoutEditLink,
	AnonymousEditLinkNotAllowedByTenant,
	NonClaimsWebapp,
	AccessDeniedToAnonGuest,
	BlockedByWhoCanShareSettings,
	BlockedByExternalShareSettings,
	AccessDeniedNotEnoughPermissions,
	AccessDeniedToExternalUser
}
