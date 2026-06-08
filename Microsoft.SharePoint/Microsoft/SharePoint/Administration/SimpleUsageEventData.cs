using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BA3 RID: 2979
	internal struct SimpleUsageEventData
	{
		// Token: 0x0400472A RID: 18218
		internal bool IsClientGenerated;

		// Token: 0x0400472B RID: 18219
		internal bool OnPrem;

		// Token: 0x0400472C RID: 18220
		internal bool NoExportToCosmos;

		// Token: 0x0400472D RID: 18221
		internal string UploaderTier;

		// Token: 0x0400472E RID: 18222
		internal bool IsPublic;

		// Token: 0x0400472F RID: 18223
		internal bool ToUsageDB;

		// Token: 0x04004730 RID: 18224
		internal bool ToCIL;

		// Token: 0x04004731 RID: 18225
		internal string DataTransformer;

		// Token: 0x04004732 RID: 18226
		internal bool HourlyReport;
	}
}
