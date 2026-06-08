using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class ChangeBatchSummaryDataPointSchema : BaseDataPointSchema
{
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

	public ChangeBatchSummaryDataPointSchema()
	{
		BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(ChangeBatchSummaryDataPointFields);
	}
}
