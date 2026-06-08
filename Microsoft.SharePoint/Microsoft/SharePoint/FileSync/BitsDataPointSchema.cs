using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033CE RID: 13262
	internal class BitsDataPointSchema : BaseDataPointSchema
	{
		// Token: 0x0601F044 RID: 127044 RVA: 0x00AAD54D File Offset: 0x00AAB74D
		public BitsDataPointSchema()
		{
			BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(BitsDataPointSchema.BitsDataPointFields);
		}

		// Token: 0x0401995E RID: 104798
		private static List<ApiDataPoint> BitsDataPointFields = new List<ApiDataPoint>
		{
			ApiDataPoint.ReqHrdBITSPacketType,
			ApiDataPoint.RspHrdBITSReceivedContentRange,
			ApiDataPoint.RspHrdBITSPacketType,
			ApiDataPoint.RspHrdBITSSessionId,
			ApiDataPoint.ParentResourceID,
			ApiDataPoint.ResourceID,
			ApiDataPoint.BITSTotalBytes,
			ApiDataPoint.BITSInternalWriteStatus,
			ApiDataPoint.BITSInternalIsNewFile
		};
	}
}
