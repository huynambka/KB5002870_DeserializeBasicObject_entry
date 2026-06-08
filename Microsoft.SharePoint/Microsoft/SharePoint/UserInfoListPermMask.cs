using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011A9 RID: 4521
	[Flags]
	internal enum UserInfoListPermMask : ulong
	{
		// Token: 0x04006A2F RID: 27183
		Authenticated = 69633UL,
		// Token: 0x04006A30 RID: 27184
		CurrentUserReadOnly = 33UL,
		// Token: 0x04006A31 RID: 27185
		CurrentUser = 37UL
	}
}
