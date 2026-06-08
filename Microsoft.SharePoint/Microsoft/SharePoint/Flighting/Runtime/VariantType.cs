using System;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AC3 RID: 6851
	public static class VariantType
	{
		// Token: 0x0400AF3F RID: 44863
		public const string Tenant = "tenant";

		// Token: 0x0400AF40 RID: 44864
		public const string User = "user";

		// Token: 0x0400AF41 RID: 44865
		public const string Farm = "farm";

		// Token: 0x0400AF42 RID: 44866
		public const string FarmLabel = "farmlabel";

		// Token: 0x0400AF43 RID: 44867
		public const string UILanguage = "uilanguage";

		// Token: 0x0400AF44 RID: 44868
		[Obsolete("use TenantReleaseTrack")]
		public const string ReleaseTrack = "releasetrack";

		// Token: 0x0400AF45 RID: 44869
		public const string TenantReleaseTrack = "tenantreleasetrack";

		// Token: 0x0400AF46 RID: 44870
		public const string UserReleaseTrack = "userreleasetrack";
	}
}
