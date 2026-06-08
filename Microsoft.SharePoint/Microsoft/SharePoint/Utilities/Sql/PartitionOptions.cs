using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CC2 RID: 11458
	[Flags]
	public enum PartitionOptions
	{
		// Token: 0x04017469 RID: 95337
		None = 0,
		// Token: 0x0401746A RID: 95338
		ShouldBackupAndRestore = 1,
		// Token: 0x0401746B RID: 95339
		PreserveIdentity = 2,
		// Token: 0x0401746C RID: 95340
		ReassignIdentity = 4,
		// Token: 0x0401746D RID: 95341
		ShouldDelete = 8,
		// Token: 0x0401746E RID: 95342
		ShouldDeleteOnlyOnMigrate = 16,
		// Token: 0x0401746F RID: 95343
		AlwaysBackupRestoreAndMigrate = 9,
		// Token: 0x04017470 RID: 95344
		AlwaysBRAndMWithIdentity = 11,
		// Token: 0x04017471 RID: 95345
		AlwaysBRAndMWithoutIdentity = 13,
		// Token: 0x04017472 RID: 95346
		ShouldDeleteWithIdentity = 10,
		// Token: 0x04017473 RID: 95347
		ShouldDeleteWithoutIdentity = 12,
		// Token: 0x04017474 RID: 95348
		AlwaysBackupRestoreAndMigrateOnlyDeleteOnMigrate = 25
	}
}
