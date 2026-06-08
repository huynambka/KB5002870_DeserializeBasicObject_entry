using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200347A RID: 13434
	[Flags]
	internal enum ResyncSupportFlags
	{
		// Token: 0x04019C30 RID: 105520
		None = 0,
		// Token: 0x04019C31 RID: 105521
		NonDeterministic = 1,
		// Token: 0x04019C32 RID: 105522
		Deterministic = 2
	}
}
