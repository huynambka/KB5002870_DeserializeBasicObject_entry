using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033D3 RID: 13267
	internal class ChangeBatchItemHeaderDataPointSchema : BaseDataPointSchema
	{
		// Token: 0x0601F04E RID: 127054 RVA: 0x00AAD7D5 File Offset: 0x00AAB9D5
		public ChangeBatchItemHeaderDataPointSchema()
		{
			BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(ChangeBatchItemHeaderDataPointSchema.ChangeBatchSummaryDataPointFields);
		}

		// Token: 0x04019963 RID: 104803
		private static List<ApiDataPoint> ChangeBatchSummaryDataPointFields = new List<ApiDataPoint>();
	}
}
