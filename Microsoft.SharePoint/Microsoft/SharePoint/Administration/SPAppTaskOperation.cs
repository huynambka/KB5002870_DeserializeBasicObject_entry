using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200069D RID: 1693
	internal enum SPAppTaskOperation
	{
		// Token: 0x04002A9E RID: 10910
		InvalidOperation,
		// Token: 0x04002A9F RID: 10911
		Deploy,
		// Token: 0x04002AA0 RID: 10912
		Swap,
		// Token: 0x04002AA1 RID: 10913
		CopyAndUpgrade,
		// Token: 0x04002AA2 RID: 10914
		ReadOnly,
		// Token: 0x04002AA3 RID: 10915
		DeprovisionOriginal,
		// Token: 0x04002AA4 RID: 10916
		Restore,
		// Token: 0x04002AA5 RID: 10917
		CreateBackup,
		// Token: 0x04002AA6 RID: 10918
		RestoreFromBackupAndUpgradeAndRemove,
		// Token: 0x04002AA7 RID: 10919
		UpgradeOriginal,
		// Token: 0x04002AA8 RID: 10920
		SecretRoll,
		// Token: 0x04002AA9 RID: 10921
		SecretRollOverwrite,
		// Token: 0x04002AAA RID: 10922
		RestoreFromRecycleBin
	}
}
