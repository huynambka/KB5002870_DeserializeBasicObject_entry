using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033D1 RID: 13265
	internal class CrudDataPointSchema : BaseDataPointSchema
	{
		// Token: 0x0601F04A RID: 127050 RVA: 0x00AAD685 File Offset: 0x00AAB885
		public CrudDataPointSchema()
		{
			BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(CrudDataPointSchema.CrudDataPointFields);
		}

		// Token: 0x04019961 RID: 104801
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
	}
}
