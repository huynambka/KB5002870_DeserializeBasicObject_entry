using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000748 RID: 1864
	internal static class AppUsageGlobals
	{
		// Token: 0x04002D74 RID: 11636
		internal const int ValueColumnSize = 2048;

		// Token: 0x04002D75 RID: 11637
		internal const int InstallLocationColumnSize = 2048;

		// Token: 0x04002D76 RID: 11638
		internal const string TableName = "AppUsage";

		// Token: 0x04002D77 RID: 11639
		internal const string IndexAppId = "IX_AppUsage_AppId";

		// Token: 0x04002D78 RID: 11640
		internal const string IndexAppInstanceId = "IX_AppUsage_AppInstanceId";

		// Token: 0x04002D79 RID: 11641
		internal const int CustomAppErrorMaxLength = 1024;
	}
}
