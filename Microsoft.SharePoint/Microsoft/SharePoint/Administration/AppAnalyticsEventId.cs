using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000725 RID: 1829
	public enum AppAnalyticsEventId
	{
		// Token: 0x04002CCF RID: 11471
		None,
		// Token: 0x04002CD0 RID: 11472
		AppInstall = 512,
		// Token: 0x04002CD1 RID: 11473
		AppUninstall,
		// Token: 0x04002CD2 RID: 11474
		AppLaunch,
		// Token: 0x04002CD3 RID: 11475
		AppInstallError,
		// Token: 0x04002CD4 RID: 11476
		AppRunTimeError,
		// Token: 0x04002CD5 RID: 11477
		AppUpgradeError,
		// Token: 0x04002CD6 RID: 11478
		AppBCSCalls,
		// Token: 0x04002CD7 RID: 11479
		AppRecycle,
		// Token: 0x04002CD8 RID: 11480
		AppRestore,
		// Token: 0x04002CD9 RID: 11481
		ViewProgress = 544
	}
}
