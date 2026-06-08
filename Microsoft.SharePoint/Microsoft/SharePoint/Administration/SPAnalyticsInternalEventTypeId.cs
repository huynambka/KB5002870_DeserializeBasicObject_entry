using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BB0 RID: 2992
	internal enum SPAnalyticsInternalEventTypeId
	{
		// Token: 0x040047A6 RID: 18342
		First = 512,
		// Token: 0x040047A7 RID: 18343
		AppInstall = 512,
		// Token: 0x040047A8 RID: 18344
		AppUninstall,
		// Token: 0x040047A9 RID: 18345
		AppLaunch,
		// Token: 0x040047AA RID: 18346
		AppInstallError,
		// Token: 0x040047AB RID: 18347
		AppRunTimeError,
		// Token: 0x040047AC RID: 18348
		AppUpgradeError,
		// Token: 0x040047AD RID: 18349
		AppBCSCalls,
		// Token: 0x040047AE RID: 18350
		AppRecycle,
		// Token: 0x040047AF RID: 18351
		AppRestore,
		// Token: 0x040047B0 RID: 18352
		ViewProgress = 544,
		// Token: 0x040047B1 RID: 18353
		Last = 544
	}
}
