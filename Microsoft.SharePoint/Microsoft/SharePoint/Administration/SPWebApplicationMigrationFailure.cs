using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DCE RID: 7630
	public enum SPWebApplicationMigrationFailure
	{
		// Token: 0x0400C5F2 RID: 50674
		Failure,
		// Token: 0x0400C5F3 RID: 50675
		SqlException,
		// Token: 0x0400C5F4 RID: 50676
		ContentDatabaseLoadException,
		// Token: 0x0400C5F5 RID: 50677
		ContentDatabaseMigrateException,
		// Token: 0x0400C5F6 RID: 50678
		SiteLoadException,
		// Token: 0x0400C5F7 RID: 50679
		SiteMigrateException,
		// Token: 0x0400C5F8 RID: 50680
		UserLoadException,
		// Token: 0x0400C5F9 RID: 50681
		UserMigrateException,
		// Token: 0x0400C5FA RID: 50682
		CallbackSetupFailure,
		// Token: 0x0400C5FB RID: 50683
		CallbackSetupException,
		// Token: 0x0400C5FC RID: 50684
		CallbackException,
		// Token: 0x0400C5FD RID: 50685
		PermissionAddException,
		// Token: 0x0400C5FE RID: 50686
		PermissionMissingException,
		// Token: 0x0400C5FF RID: 50687
		PermissionRemoveException,
		// Token: 0x0400C600 RID: 50688
		SiteRecrawlEventNotSet
	}
}
