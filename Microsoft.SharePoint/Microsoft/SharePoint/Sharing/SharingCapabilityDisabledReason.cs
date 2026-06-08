using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E2F RID: 7727
	[ClientCallableType(IsBeta = true, Internal = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public enum SharingCapabilityDisabledReason
	{
		// Token: 0x0400C7A6 RID: 51110
		Unavailable = -1,
		// Token: 0x0400C7A7 RID: 51111
		None,
		// Token: 0x0400C7A8 RID: 51112
		Disabled,
		// Token: 0x0400C7A9 RID: 51113
		NotShareableByLink,
		// Token: 0x0400C7AA RID: 51114
		ParentListIsPrivate,
		// Token: 0x0400C7AB RID: 51115
		ParentListIsCatalogDocLib,
		// Token: 0x0400C7AC RID: 51116
		NotSupportedByWOPI,
		// Token: 0x0400C7AD RID: 51117
		IRMIsEnabled,
		// Token: 0x0400C7AE RID: 51118
		DocumentIsProtectedByDLP,
		// Token: 0x0400C7AF RID: 51119
		ForceCheckoutEditLink,
		// Token: 0x0400C7B0 RID: 51120
		AnonymousEditLinkNotAllowedByTenant,
		// Token: 0x0400C7B1 RID: 51121
		NonClaimsWebapp,
		// Token: 0x0400C7B2 RID: 51122
		AccessDeniedToAnonGuest,
		// Token: 0x0400C7B3 RID: 51123
		BlockedByWhoCanShareSettings,
		// Token: 0x0400C7B4 RID: 51124
		BlockedByExternalShareSettings,
		// Token: 0x0400C7B5 RID: 51125
		AccessDeniedNotEnoughPermissions,
		// Token: 0x0400C7B6 RID: 51126
		AccessDeniedToExternalUser
	}
}
