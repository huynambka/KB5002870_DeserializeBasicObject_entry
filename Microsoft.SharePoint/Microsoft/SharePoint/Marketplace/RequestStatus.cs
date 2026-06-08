using System;

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x0200065C RID: 1628
	internal enum RequestStatus
	{
		// Token: 0x040027B3 RID: 10163
		None,
		// Token: 0x040027B4 RID: 10164
		OK,
		// Token: 0x040027B5 RID: 10165
		AssetUnknown,
		// Token: 0x040027B6 RID: 10166
		Removed,
		// Token: 0x040027B7 RID: 10167
		NoEntitlement,
		// Token: 0x040027B8 RID: 10168
		DownloadsExceeded,
		// Token: 0x040027B9 RID: 10169
		ExpiredToken,
		// Token: 0x040027BA RID: 10170
		Malformed,
		// Token: 0x040027BB RID: 10171
		Revoked,
		// Token: 0x040027BC RID: 10172
		ServerError,
		// Token: 0x040027BD RID: 10173
		BadRequest,
		// Token: 0x040027BE RID: 10174
		LimitedTrial,
		// Token: 0x040027BF RID: 10175
		TrialNotSupported,
		// Token: 0x040027C0 RID: 10176
		EntitlementDeactivated,
		// Token: 0x040027C1 RID: 10177
		VersionMismatch,
		// Token: 0x040027C2 RID: 10178
		WrongClientVersion,
		// Token: 0x040027C3 RID: 10179
		Max = 15
	}
}
