using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FCB RID: 8139
	[Flags]
	internal enum SPAuthenticationSessionAttributes : long
	{
		// Token: 0x0400D238 RID: 53816
		None = 0L,
		// Token: 0x0400D239 RID: 53817
		IsPersistent = 1L,
		// Token: 0x0400D23A RID: 53818
		IsBrowser = 2L,
		// Token: 0x0400D23B RID: 53819
		IsSmartClient = 4L,
		// Token: 0x0400D23C RID: 53820
		IsWebDavClient = 8L,
		// Token: 0x0400D23D RID: 53821
		IsFileDomainClient = 16L,
		// Token: 0x0400D23E RID: 53822
		IsDomainJoinedDevice = 32L,
		// Token: 0x0400D23F RID: 53823
		IsMultiFactorAuth = 64L,
		// Token: 0x0400D240 RID: 53824
		IsCompliantDevice = 128L,
		// Token: 0x0400D241 RID: 53825
		IsAnonymousGuest = 256L,
		// Token: 0x0400D242 RID: 53826
		IsDeviceStateEvaluated = 512L,
		// Token: 0x0400D243 RID: 53827
		IsTimeOfAccessUser = 1024L,
		// Token: 0x0400D244 RID: 53828
		IsDirectoryGuestUser = 2048L
	}
}
