using System;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C9C RID: 3228
	public enum SPBackupRestorePhaseType
	{
		// Token: 0x04004DDD RID: 19933
		NotSelected = -2,
		// Token: 0x04004DDE RID: 19934
		NotStarted,
		// Token: 0x04004DDF RID: 19935
		Starting,
		// Token: 0x04004DE0 RID: 19936
		OnPrepareBackup,
		// Token: 0x04004DE1 RID: 19937
		OnBackup,
		// Token: 0x04004DE2 RID: 19938
		OnBackupComplete,
		// Token: 0x04004DE3 RID: 19939
		OnPreRestore,
		// Token: 0x04004DE4 RID: 19940
		OnRestore,
		// Token: 0x04004DE5 RID: 19941
		OnPostRestore,
		// Token: 0x04004DE6 RID: 19942
		Done,
		// Token: 0x04004DE7 RID: 19943
		Abort,
		// Token: 0x04004DE8 RID: 19944
		Error
	}
}
