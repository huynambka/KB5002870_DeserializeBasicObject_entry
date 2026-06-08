using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003084 RID: 12420
	internal enum SPUpgradeOperationFlags
	{
		// Token: 0x04019196 RID: 102806
		None,
		// Token: 0x04019197 RID: 102807
		Recursive,
		// Token: 0x04019198 RID: 102808
		ConsoleOutput,
		// Token: 0x04019199 RID: 102809
		ForceOverride = 4,
		// Token: 0x0401919A RID: 102810
		VisualUpgrade = 8,
		// Token: 0x0401919B RID: 102811
		ReghostPages = 16,
		// Token: 0x0401919C RID: 102812
		MajorVersionUpgrade = 32,
		// Token: 0x0401919D RID: 102813
		SingleClickInstall = 64,
		// Token: 0x0401919E RID: 102814
		V2VSiteUpgrade = 128,
		// Token: 0x0401919F RID: 102815
		UseSnapshot = 256
	}
}
