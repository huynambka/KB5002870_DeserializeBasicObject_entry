using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class CrudDataPointSchema : BaseDataPointSchema
{
	private static List<ApiDataPoint> CrudDataPointFields = new List<ApiDataPoint>
	{
		ApiDataPoint.CrudBatchCount,
		ApiDataPoint.CrudWriteMode,
		ApiDataPoint.CrudUpateOperation,
		ApiDataPoint.CrudItemType,
		ApiDataPoint.ParentResourceID,
		ApiDataPoint.CrudFragmentID,
		ApiDataPoint.CrudWriteStatus,
		ApiDataPoint.CrudIsDeleted,
		ApiDataPoint.CrudBITSBytesCommitted,
		ApiDataPoint.ReqHdrTransactionID,
		ApiDataPoint.SourceResourceId,
		ApiDataPoint.SourceETag,
		ApiDataPoint.SegmentLength,
		ApiDataPoint.DateCreatedOnClient,
		ApiDataPoint.DateModifiedOnClient,
		ApiDataPoint.DateCreated,
		ApiDataPoint.DateModified
	};

	public CrudDataPointSchema()
	{
		BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(CrudDataPointFields);
	}
}
