using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class ChangeBatchItemHeaderDataPointSchema : BaseDataPointSchema
{
	private static List<ApiDataPoint> ChangeBatchSummaryDataPointFields = new List<ApiDataPoint>();

	public ChangeBatchItemHeaderDataPointSchema()
	{
		BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(ChangeBatchSummaryDataPointFields);
	}
}
