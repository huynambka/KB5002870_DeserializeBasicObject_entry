using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class DefaultDataPointSchema : BaseDataPointSchema
{
	private static List<ApiDataPoint> DefaultDataPointFields = new List<ApiDataPoint>();

	public DefaultDataPointSchema()
	{
		BaseDataPointSchema.Schema = BaseDataPointSchema.BuildDataPointSchema(DefaultDataPointFields);
	}
}
