using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000673 RID: 1651
	[Flags]
	internal enum SPAppDisableAuthority : byte
	{
		// Token: 0x040029DA RID: 10714
		None = 0,
		// Token: 0x040029DB RID: 10715
		Local = 1,
		// Token: 0x040029DC RID: 10716
		Marketplace = 2
	}
}
