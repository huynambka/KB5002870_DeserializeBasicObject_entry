using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033D2 RID: 13266
	internal class ChangeBatchSummaryDataPointSchema : BaseDataPointSchema
	{
		// Token: 0x0601F04C RID: 127052 RVA: 0x00AAD73D File Offset: 0x00AAB93D
		public ChangeBatchSummaryDataPointSchema()
		{
			BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(ChangeBatchSummaryDataPointSchema.ChangeBatchSummaryDataPointFields);
		}

		// Token: 0x04019962 RID: 104802
		private static List<ApiDataPoint> ChangeBatchSummaryDataPointFields = new List<ApiDataPoint>
		{
			ApiDataPoint.CrudBatchCount,
			ApiDataPoint.CbFolderCnt,
			ApiDataPoint.CbDocumentCnt,
			ApiDataPoint.CbCreateCnt,
			ApiDataPoint.CbBitsCommitCnt,
			ApiDataPoint.CbMoveCnt,
			ApiDataPoint.CbRenameCnt,
			ApiDataPoint.CbDeleteCnt,
			ApiDataPoint.CbDeleteIfEmptyCnt,
			ApiDataPoint.CbIsDeletedCnt,
			ApiDataPoint.CbWriteStatusList,
			ApiDataPoint.CbInternalID,
			ApiDataPoint.CbFileCopyCnt
		};
	}
}
