using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200067B RID: 1659
	public enum SPAppJobOperation
	{
		// Token: 0x04002A1B RID: 10779
		InvalidOperation,
		// Token: 0x04002A1C RID: 10780
		Install,
		// Token: 0x04002A1D RID: 10781
		Uninstall,
		// Token: 0x04002A1E RID: 10782
		Upgrade,
		// Token: 0x04002A1F RID: 10783
		Disable,
		// Token: 0x04002A20 RID: 10784
		Restore,
		// Token: 0x04002A21 RID: 10785
		SecretRoll,
		// Token: 0x04002A22 RID: 10786
		Recycle,
		// Token: 0x04002A23 RID: 10787
		RestoreFromRecycleBin
	}
}
