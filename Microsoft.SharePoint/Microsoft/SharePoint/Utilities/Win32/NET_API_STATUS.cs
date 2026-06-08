using System;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037D4 RID: 14292
	internal enum NET_API_STATUS
	{
		// Token: 0x0401ACF1 RID: 109809
		NERR_Success,
		// Token: 0x0401ACF2 RID: 109810
		ERROR_ACCESS_DENIED = 5,
		// Token: 0x0401ACF3 RID: 109811
		ERROR_NO_SUCH_MEMBER = 1387,
		// Token: 0x0401ACF4 RID: 109812
		ERROR_MEMBER_IN_ALIAS = 1378,
		// Token: 0x0401ACF5 RID: 109813
		ERROR_INVALID_MEMBER = 1388,
		// Token: 0x0401ACF6 RID: 109814
		ERROR_NO_SUCH_ALIAS = 1376,
		// Token: 0x0401ACF7 RID: 109815
		NERR_BASE = 2100,
		// Token: 0x0401ACF8 RID: 109816
		NERR_GroupNotFound = 2220,
		// Token: 0x0401ACF9 RID: 109817
		NERR_UserNotFound,
		// Token: 0x0401ACFA RID: 109818
		NERR_NotPrimary = 2226,
		// Token: 0x0401ACFB RID: 109819
		NERR_SpeGroupOp = 2234,
		// Token: 0x0401ACFC RID: 109820
		NERR_UserInGroup = 2236,
		// Token: 0x0401ACFD RID: 109821
		NERR_InvalidComputer = 2351
	}
}
