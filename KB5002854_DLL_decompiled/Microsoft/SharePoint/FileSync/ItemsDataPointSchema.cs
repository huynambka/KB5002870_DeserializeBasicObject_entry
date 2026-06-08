using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class ItemsDataPointSchema : BaseDataPointSchema
{
	private static List<ApiDataPoint> ItemsDataPointFields = new List<ApiDataPoint>
	{
		ApiDataPoint.ReqQryStrDepth,
		ApiDataPoint.ReqQryStrWeb3sPaging,
		ApiDataPoint.ResourceID
	};

	public ItemsDataPointSchema()
	{
		BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(ItemsDataPointFields);
	}
}
