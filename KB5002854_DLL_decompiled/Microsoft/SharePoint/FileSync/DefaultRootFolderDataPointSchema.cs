using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class DefaultRootFolderDataPointSchema : BaseDataPointSchema
{
	private static List<ApiDataPoint> DefaultRootFolderDataPointFields = new List<ApiDataPoint>
	{
		ApiDataPoint.ReqQryStrDepth,
		ApiDataPoint.ReqQryStrMaxItemCount,
		ApiDataPoint.ReqQryStrWeb3sPaging
	};

	public DefaultRootFolderDataPointSchema()
	{
		BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(DefaultRootFolderDataPointFields);
	}
}
