using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DC7 RID: 7623
	internal class SPPrincipalMigrationEventCounter
	{
		// Token: 0x0400C5BA RID: 50618
		public int ContentDatabaseCount;

		// Token: 0x0400C5BB RID: 50619
		public int SPSiteCount;

		// Token: 0x0400C5BC RID: 50620
		public int SPSiteSuccess;

		// Token: 0x0400C5BD RID: 50621
		public int SPSitesSkipped;

		// Token: 0x0400C5BE RID: 50622
		public int SPSitesNotInContentDb;

		// Token: 0x0400C5BF RID: 50623
		public int SPSitesCouldNotUnlock;

		// Token: 0x0400C5C0 RID: 50624
		public int SPSitesMigrationError;

		// Token: 0x0400C5C1 RID: 50625
		public int UserNotInSourceFormatCount;

		// Token: 0x0400C5C2 RID: 50626
		public int UserAlreadyMigrated;

		// Token: 0x0400C5C3 RID: 50627
		public int UserUnhandledCount;

		// Token: 0x0400C5C4 RID: 50628
		public int UserSucceededCount;

		// Token: 0x0400C5C5 RID: 50629
		public int UserFailedCount;

		// Token: 0x0400C5C6 RID: 50630
		public int UserPendingCount;

		// Token: 0x0400C5C7 RID: 50631
		public int UserSkipped;

		// Token: 0x0400C5C8 RID: 50632
		public int UserIgnoredCount;
	}
}
