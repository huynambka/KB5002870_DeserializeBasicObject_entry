using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EB8 RID: 7864
	internal class SPSharingConstants
	{
		// Token: 0x0400CAFB RID: 51963
		internal const SPShareRights ExternalShareRights = SPShareRights.GuestView | SPShareRights.GuestEdit | SPShareRights.AnonymousView | SPShareRights.AnonymousEdit;

		// Token: 0x0400CAFC RID: 51964
		internal const SPShareRights GuestShareRights = SPShareRights.GuestView | SPShareRights.GuestEdit;

		// Token: 0x0400CAFD RID: 51965
		internal const string SharePointBannerPath = "/images/SharePointBanner.png";

		// Token: 0x0400CAFE RID: 51966
		internal const string OneDriveBannerPath = "/images/OneDriveBanner.png";
	}
}
