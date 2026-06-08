using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200082C RID: 2092
	[Flags]
	public enum SPDatabaseMigrationOptions
	{
		// Token: 0x04003493 RID: 13459
		None = 0,
		// Token: 0x04003494 RID: 13460
		Overwrite = 1,
		// Token: 0x04003495 RID: 13461
		CleanupOnFailure = 2,
		// Token: 0x04003496 RID: 13462
		UseLinkedSqlServer = 4
	}
}
