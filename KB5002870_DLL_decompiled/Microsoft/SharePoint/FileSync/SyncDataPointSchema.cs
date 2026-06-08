using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class SyncDataPointSchema : BaseDataPointSchema
{
	private static List<ApiDataPoint> SyncDataPointFields = new List<ApiDataPoint>
	{
		ApiDataPoint.ReqQryStrMaxItemCount,
		ApiDataPoint.ReqHdrSyncOptions,
		ApiDataPoint.RspHdrHasMoreData,
		ApiDataPoint.RspHdrSyncStatus,
		ApiDataPoint.ReqHdrTransactionID,
		ApiDataPoint.SyncNumItems,
		ApiDataPoint.SyncNumFiles,
		ApiDataPoint.SyncNumFolders,
		ApiDataPoint.SyncNumIsDeleted
	};

	public SyncDataPointSchema()
	{
		BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(SyncDataPointFields);
	}
}
