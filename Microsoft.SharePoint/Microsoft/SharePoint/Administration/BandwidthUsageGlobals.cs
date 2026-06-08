using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200075F RID: 1887
	internal static class BandwidthUsageGlobals
	{
		// Token: 0x04002DD1 RID: 11729
		internal const int ValueColumnSize = 2048;

		// Token: 0x04002DD2 RID: 11730
		internal const int InstallLocationColumnSize = 2048;

		// Token: 0x04002DD3 RID: 11731
		internal const string TableName = "BandwidthUsage";

		// Token: 0x04002DD4 RID: 11732
		internal const string IndexProductId = "IX_BandwidthUsage_ProductId";

		// Token: 0x04002DD5 RID: 11733
		internal const string IndexComponentId = "IX_BandwidthUsage_ComponentId";

		// Token: 0x04002DD6 RID: 11734
		internal const int CustomAppErrorMaxLength = 1024;
	}
}
