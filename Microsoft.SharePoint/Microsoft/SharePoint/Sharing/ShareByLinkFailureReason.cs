using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EA8 RID: 7848
	internal enum ShareByLinkFailureReason
	{
		// Token: 0x0400CAA1 RID: 51873
		None,
		// Token: 0x0400CAA2 RID: 51874
		ForceCheckoutEditLink,
		// Token: 0x0400CAA3 RID: 51875
		Disabled,
		// Token: 0x0400CAA4 RID: 51876
		NotSupportedByWOPI,
		// Token: 0x0400CAA5 RID: 51877
		ListItemNotFound,
		// Token: 0x0400CAA6 RID: 51878
		ParentListIsPrivate,
		// Token: 0x0400CAA7 RID: 51879
		DocLibIsCatalog,
		// Token: 0x0400CAA8 RID: 51880
		IRMIsEnabled,
		// Token: 0x0400CAA9 RID: 51881
		NonClaimsWebapp,
		// Token: 0x0400CAAA RID: 51882
		ParentListIsNull,
		// Token: 0x0400CAAB RID: 51883
		RoledefinitionNotFound,
		// Token: 0x0400CAAC RID: 51884
		ListItemNotShareableByLink,
		// Token: 0x0400CAAD RID: 51885
		AccessDeniedToAnonGuest,
		// Token: 0x0400CAAE RID: 51886
		AccessDeniedNotEnoughPermissions,
		// Token: 0x0400CAAF RID: 51887
		DocumentIsProtectedByDLP,
		// Token: 0x0400CAB0 RID: 51888
		AnonymousEditLinkNotAllowedByTenant,
		// Token: 0x0400CAB1 RID: 51889
		UserBlockedByWhoCanShareSettings,
		// Token: 0x0400CAB2 RID: 51890
		ShareDoesNotExist,
		// Token: 0x0400CAB3 RID: 51891
		ExternalInviteeNotAllowed,
		// Token: 0x0400CAB4 RID: 51892
		SecurableNotFound,
		// Token: 0x0400CAB5 RID: 51893
		UserIsInBlockedSecurityGroupForODB
	}
}
