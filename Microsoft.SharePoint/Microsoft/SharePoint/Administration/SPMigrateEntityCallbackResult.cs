using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DD0 RID: 7632
	public enum SPMigrateEntityCallbackResult
	{
		// Token: 0x0400C60A RID: 50698
		Failure,
		// Token: 0x0400C60B RID: 50699
		Success,
		// Token: 0x0400C60C RID: 50700
		AlreadyMigrated,
		// Token: 0x0400C60D RID: 50701
		Skipped,
		// Token: 0x0400C60E RID: 50702
		FailureInvalidContext,
		// Token: 0x0400C60F RID: 50703
		FailureCorruptEntityData,
		// Token: 0x0400C610 RID: 50704
		UnmigratedUnhandledEntityData,
		// Token: 0x0400C611 RID: 50705
		UnmigratedNotInSourceFormat,
		// Token: 0x0400C612 RID: 50706
		UnmigratedIgnored
	}
}
