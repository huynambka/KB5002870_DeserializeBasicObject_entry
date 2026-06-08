using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200081B RID: 2075
	internal enum SPContentDatabaseAddFlags
	{
		// Token: 0x0400343D RID: 13373
		ForceDeleteLocks = 1,
		// Token: 0x0400343E RID: 13374
		AllowUpgrade,
		// Token: 0x0400343F RID: 13375
		FlushChangeLog = 4,
		// Token: 0x04003440 RID: 13376
		PreserveOldUserExperience = 8,
		// Token: 0x04003441 RID: 13377
		ChangeLastModifiedTimeForSync = 16,
		// Token: 0x04003442 RID: 13378
		SkipIntegrityChecks = 32,
		// Token: 0x04003443 RID: 13379
		NoB2BSiteUpgrade = 64,
		// Token: 0x04003444 RID: 13380
		CreateFromScratch = 128,
		// Token: 0x04003445 RID: 13381
		CreateByMitosis = 256,
		// Token: 0x04003446 RID: 13382
		BlockNewContentDatabaseWhenMounting = 512,
		// Token: 0x04003447 RID: 13383
		SkipWebApplicationUpdate = 1024,
		// Token: 0x04003448 RID: 13384
		CloseDatabaseForNewSites = 2048,
		// Token: 0x04003449 RID: 13385
		IsLogicalReadOnly = 4096,
		// Token: 0x0400344A RID: 13386
		CloseDatabaseForNewTenants = 8192
	}
}
