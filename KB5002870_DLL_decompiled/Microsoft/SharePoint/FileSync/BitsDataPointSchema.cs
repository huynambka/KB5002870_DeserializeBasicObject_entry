using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class BitsDataPointSchema : BaseDataPointSchema
{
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

	public BitsDataPointSchema()
	{
		BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(BitsDataPointFields);
	}
}
