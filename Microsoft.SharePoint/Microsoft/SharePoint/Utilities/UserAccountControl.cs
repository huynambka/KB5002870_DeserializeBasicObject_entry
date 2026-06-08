using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002117 RID: 8471
	[Flags]
	internal enum UserAccountControl
	{
		// Token: 0x0400D84B RID: 55371
		None = 0,
		// Token: 0x0400D84C RID: 55372
		Script = 1,
		// Token: 0x0400D84D RID: 55373
		AccountDisable = 2,
		// Token: 0x0400D84E RID: 55374
		HomeDirRequired = 4,
		// Token: 0x0400D84F RID: 55375
		LockOut = 8
	}
}
