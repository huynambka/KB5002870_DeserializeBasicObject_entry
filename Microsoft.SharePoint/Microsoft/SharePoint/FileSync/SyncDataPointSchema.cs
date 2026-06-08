using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033D0 RID: 13264
	internal class SyncDataPointSchema : BaseDataPointSchema
	{
		// Token: 0x0601F048 RID: 127048 RVA: 0x00AAD60D File Offset: 0x00AAB80D
		public SyncDataPointSchema()
		{
			BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(SyncDataPointSchema.SyncDataPointFields);
		}

		// Token: 0x04019960 RID: 104800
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
	}
}
