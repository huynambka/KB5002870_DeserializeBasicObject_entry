using System;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x020001B2 RID: 434
	internal static class SPStorefrontAppInstanceStatus
	{
		// Token: 0x04001046 RID: 4166
		internal const int InvalidStatus = 0;

		// Token: 0x04001047 RID: 4167
		internal const int Installing = 1;

		// Token: 0x04001048 RID: 4168
		internal const int Canceling = 7;

		// Token: 0x04001049 RID: 4169
		internal const int Uninstalling = 4;

		// Token: 0x0400104A RID: 4170
		internal const int Installed = 5;

		// Token: 0x0400104B RID: 4171
		internal const int Upgrading = 8;

		// Token: 0x0400104C RID: 4172
		internal const int Initialized = 9;

		// Token: 0x0400104D RID: 4173
		internal const int UpgradeCanceling = 10;

		// Token: 0x0400104E RID: 4174
		internal const int SecretRolling = 13;
	}
}
